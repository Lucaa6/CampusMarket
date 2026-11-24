# CampusMarket 

## Team
* Covalciuc Luca Mihnea
* Bulgarescu Vlad Iulian
* Cocuț Alexandru-Emanuel


## 1. Project Description
A second-hand marketplace on campus: textbooks, problem sets, laptops, lab equipment. It makes
sense from the first week of a semester, and the AI answers the question every seller has: “what should
I ask for it?”.

## 2. Domain and Main Rules
We have three main concepts in our project: **Listing** (the item for sale), **Member** (the user), and **Reservation**.

**Main Rules:**
* **Listing States:** An item goes from Draft -> Active -> Reserved -> Sold.
* **Reservations:** A buyer can only reserve up to 3 items at a time. The reservation expires in 48 hours. Sellers can't reserve their own items.
* **The Hard Rule:** If two buyers try to click "Reserve" on the same item at the exact same time, only one will get it. The system checks a `Version` number and gives a "409 Conflict" error to the second buyer.

---

## 3. Database Schema Diagram 

<p align="center">
  <img src="./diagrams/DataBase.png" alt="Database">
</p>

**What happens in this diagram:**
This shows our three main tables. A `MEMBER` can create many `LISTINGS` (as a seller) and can make many `RESERVATIONS` (as a buyer). However, a `LISTING` can only have one active `RESERVATION` at a time. The tables are linked using Foreign Keys (like `SellerId` or `BuyerId`).

---

## 4. Use Case Diagram

<p align="center">
  <img src="./diagrams/UseCase.png" alt="Use Case Diagram">
</p>

**What happens in this diagram:**
This diagram shows what our two main actors can do. 
The **Seller** can make an account, add an item, ask the AI for a price suggestion, and confirm when an item is sold. 
The **Buyer** can also make an account, search for items, reserve an item, or cancel a reservation.

---



## 5. Listing State Diagram

To make our state management easy to understand, here is the visual lifecycle of an item in our system. A listing can only move forward or backward through these specific states, which prevents invalid actions (like trying to buy an item that is already sold).

<p align="center">
  <img src="./diagrams/StateDiagram.png" alt="State Diagram">
</p>


---

## 6. Business Logic

We implemented real rules, not just a simple database saver.

**Listing Lifecycle** 
* First, an item is a `Draft`. 
* Then, the seller publishes it and it becomes `Active`. 
* When someone wants it, it becomes `Reserved` so others can't take it.
* Finally, it becomes `Sold`.

<br>

**Handling Concurrent Reservations**
* We use a `Version` field in the database to prevent double-booking. 
* If two people reserve the same item at the same time, the system compares the versions. 
* One request saves successfully, and the other gets an HTTP 409 Conflict error.

<br>

**Time Rules**
* Reservations expire after exactly 48 hours.
* We use a tool called `TimeProvider` to check the time (reservations, new listings and new members), which makes it much easier to write tests for our code without relying on the system clock.
* An expired reservation does not keep the listing blocked: a background worker (`ReservationExpiryWorker`, every `ReservationExpiry:IntervalSeconds`, default 60) marks it `Expired` and the listing becomes `Active` again. `ReserveListing` also releases an overdue reservation on the spot, so a buyer never has to wait for the next tick.

**Defence in depth for the hard rule**
* `Version` is an EF concurrency token on `Listing` (first line of defence).
* A partial unique index on `Reservations(ListingId) WHERE Status = 'Active'` guarantees a single active reservation per listing even if the version check were bypassed.
* Repositories translate both failures into `ConcurrencyConflictException`; every handler maps it to **409 Conflict**.
* `Members.Email` has a unique index; a race on e-mail registration ends in the same 409 as the normal duplicate check.

---

## 7. Vertical Slices Architecture

We divided our code into small, isolated features (slices). Each slice handles exactly one request from start to finish.

**A. Users**
* `CreateMember`: Registers a new user.
* `GetMyReservations`: Shows a user what items they currently reserved.

<br>

**B. Managing Listings**
* `CreateListing`: Adds a new item as a Draft.
* `PublishListing`: Makes the item Active and visible.
* `GetListings`: Searches for items using filters (like category or price) and pagination.
* `GetListingById`: Shows details for just one item.

<br>

**C. Core Actions**
* `ReserveListing`: Checks if the user can reserve the item and handles the concurrency rule.
* `CancelReservation`: Cancels a reservation and makes the item Active again.
* `ConfirmSale`: The seller marks the reserved item as Sold.

---

## 8. API Routes & Errors

| Method | Endpoint | Description | Errors we handle |
| :--- | :--- | :--- | :--- |
| **POST** | `/api/members` | Register a new member | 400: Invalid data.<br>409: Email already used. |
| **POST** | `/api/listings` | Create a draft listing | 400: Bad category, negative price or unknown seller. |
| **POST** | `/api/listings/{id}/publish` | Move listing to Active | 404: Item not found.<br>409: Modified concurrently. |
| **GET** | `/api/listings` | Search listings (filters + stable paging, page size 1-100) | 400: Invalid page number / size. |
| **GET** | `/api/listings/{id}` | Get specific listing | 404: Item not found. |
| **POST** | `/api/listings/{id}/reserve` | Reserve a listing | **409**: Concurrency conflict.<br>**400**: Too many reservations or already sold. |
| **POST** | `/api/reservations/{id}/cancel` | Cancel reservation | 400: Reservation already expired. |
| **POST** | `/api/listings/{id}/confirm-sale` | Mark listing as Sold | 400: Item is not reserved. |
| **GET** | `/api/members/{id}/reservations`| View my reservations| 404: Member not found. |
| **POST** | `/api/listings/price-suggestion`| Get AI suggested price | *Planned (sprint 5-6), not implemented yet.* |

---

## 9. AI Module (Price Suggestion) - planned, not implemented yet

We built an AI feature using ML.NET (FastTree model) to suggest prices for sellers.

* **What it looks at:** It checks the item's Category, Condition, Age, and the initial asking price.
* **What it tries to guess:** The actual price the item will sell for.
* **How we train it:** To suggest a price, the ML.NET model needs to look at historical sales. Since our application is brand new and the database is empty, we will write a script to generate a synthetic CSV file filled with simulated sales data. We will use a separate console tool to train the model on this CSV, which will output a price-model.zip file. Our main API will load this zip file at startup to make predictions. In the future, the model can be retrained using real items from our database that reach the 'Sold' status
* **Good to know:** The AI only gives a suggestion. It is up to the seller to accept it or put their own price. We will evaluate the AI by checking its Mean Absolute Error (MAE) against a simple average price.

---

## 10. Execution Plan 

The work is split into 6 sprints, each taking 2 weeks.

* **Sprint 1:** Set up the GitHub repo, the .NET project, and the database. Make the simple features to create users and draft items.
* **Sprint 2:** Add features to view items, filter them, and publish drafts so they become active.
* **Sprint 3:** Build the Reservation logic. This is the hardest part because we have to test the 409 Conflict rule (two people clicking at the same time).
* **Sprint 4:** Finish the domain logic. Add features to cancel a reservation (before the 48h limit) and to confirm a sale.
* **Sprint 5:** Start the AI part. Write a script to generate the fake CSV data and train the ML.NET model to get the `.zip` file.
* **Sprint 6:** Connect the trained AI model to our API (`price-suggestion` endpoint), finish up testing, and prepare the final presentation.

*(Note: This plan is a guideline and might suffer changes depending on our progress and any technical issues we encounter.)*


---

## 11. CRUD Slices (Members & Listings) – How to run

1. **Run the API:** `dotnet run` in the project folder (needs the .NET 10 SDK); it listens on `http://localhost:5253`.
2. **Import the collection:** in Postman click *Import* and pick `postman/CampusMarket.postman_collection.json` (the `baseUrl` variable is already set to `http://localhost:5253`).
3. **Run it:** right-click the collection → *Run collection*, keeping the order (Members first, then Listings). Every request has automated tests, so all of them should be green.

| Method | Route | Slice | Success | Errors |
| :--- | :--- | :--- | :--- | :--- |
| POST | `/api/listings` | `CreateListing` | 201 + `Location` | 400 |
| GET | `/api/listings/{id}` | `GetListingById` | 200 | 404 |
| GET | `/api/listings?category=&status=` | `GetListings` | 200 | 400 (bad status) |
| PUT | `/api/listings/{id}` | `UpdateListing` | 200 | 400, 404, 409 (sold listing) |
| DELETE | `/api/listings/{id}` | `DeleteListing` | 204 | 404 |
| POST | `/api/members` | `CreateMember` | 201 + `Location` | 400, 409 (email taken) |
| GET | `/api/members/{id}` | `GetMemberById` | 200 | 404 |
| GET | `/api/members?email=` | `GetMembers` | 200 | – |
| PUT | `/api/members/{id}` | `UpdateMember` | 200 | 400, 404, 409 (email taken) |
| DELETE | `/api/members/{id}` | `DeleteMember` | 204 | 404 |

All 4xx responses use the same `ProblemDetails` body (`status`, `title`, `detail`), including 404.

OpenAPI: in the `Development` environment the API description is served at `/openapi/v1.json`.

Existing local database? `EnsureCreated` does not alter existing tables: delete `campusmarket.db` once so the new unique indexes are created.

Error mapping: the domain throws `ArgumentException` for invalid data (→ 400) and `InvalidOperationException` for a rule broken by the current state (→ 409). A missing item is `null` / `false` from the repository (→ 404). The endpoints only depend on `IListingRepository`, `IMemberRepository` and the domain service `MemberDirectory` (unique email), never on the in-memory classes.

---

## 12. Unit tests & coverage

1. Run the tests: `dotnet test tests/CampusMarket.Tests` (xUnit + FluentAssertions 7.*, hand-written fakes, no mocking library).
2. Collect coverage: `dotnet test tests/CampusMarket.Tests --settings tests/coverage.runsettings --collect:"XPlat Code Coverage" --results-directory tests/TestResults`
3. Install the report tool once: `dotnet tool install --global dotnet-reportgenerator-globaltool`
4. Build the report: `reportgenerator -reports:"tests/TestResults/**/coverage.cobertura.xml" -targetdir:coverage-report -reporttypes:"Html;TextSummary;MarkdownSummaryGithub"`
5. Open `coverage-report/index.html` (target: 100% of `Domain` and handlers; exclusions are listed in `COVERAGE.md`).




## Sprint Plan & Task Assignments week 7

### 1. Covalciuc Luca (Auth, Users & API Architecture)

* **\[Feature\] Auth System:** Implementare sistem complet de autentificare (Login + Register User).

* **\[Feature\] API Versioning:** Implementare versionare API (ex: `/api/v1/listings`) conform cerințelor arhitecturale.

* **\[Refactoring\] RESTful API Design:** Restructurarea endpoint-urilor. Redenumirea controllerelor/endpoint-urilor (eliminarea prefixelor `Get` din rute, ex: `GetListingsEndpoint` devine parte din `ListingsEndpoints`), lăsând verbele HTTP să dicteze acțiunea.

### 2. Alex Cocut (AI Module, ML.NET Integration & Analytics)

* **\[Data Pipeline\]** Generarea setului de date sintetic (CSV marcat ca `synthetic`) și dezvoltarea unui tool separat (Console App) pentru antrenarea algoritmului FastTree, rezultând fișierul `price-model.zip`.

* **\[CQRS & API\]** Implementarea `SuggestPriceQuery`, `SuggestPriceHandler` și endpoint-ul `POST /api/v1/listings/price-suggestion` care returnează prețul sugerat și marja de eroare (± RMSE).

* **\[Performance\]** Configurarea serviciului ML.NET în `Program.cs` utilizând `PredictionEnginePool` (Singleton) pentru a preveni blocajele de memorie la fiecare request.

* **\[Evaluation\]** Implementarea comparației cu "Trivial Baseline": un serviciu care calculează prețul mediu per categorie din baza de date pentru a demonstra eficiența modelului ML comparativ cu o medie matematică simplă.

### 3. Andrei Miron (Core Business Rules & Concurrency)

* **\[Feature\] Optimistic Concurrency:** Adăugarea coloanei `Version` pe anunțuri și gestionarea erorilor `HTTP 409 Conflict` pentru a preveni rezervarea simultană a aceluiași produs de către doi utilizatori.

* **\[Feature\] Business Validations:**

  * Un cumpărător = maxim 3 rezervări active.

  * Un vânzător nu își poate rezerva propriul anunț.

  * Anunțurile cu status "Sold" nu pot fi rezervate.

* **\[Feature\] TimeProvider Integration:** Crearea unui mecanism (Background Service / Scheduled Job) bazat pe `TimeProvider` pentru expirarea și eliberarea automată a rezervărilor după 48 de ore.

### 4. Vlad Bulgarescu (Technical Debt & Test Engineering)

* **\[Refactoring\] Async EF Core:** Migrarea metodelor `SaveChanges` din Repository-uri către `SaveChangesAsync(cancellationToken)` pentru optimizarea managementului thread-urilor.

* **\[Refactoring\] C# 12 Primary Constructors:** Revizuirea claselor pentru utilizarea corectă a Primary Constructors.

* **\[Testing Cleanup\]**

  * Eliminarea utilizării generării aleatoare (`new Guid()`) în teste, înlocuindu-le cu valori deterministe pentru a preveni testele flaky.

  * Curățarea claselor de tip Builder (eliminarea `Assert`-urilor din ele; rămân strict în fișierele de test).

  * Corectarea asserturilor CQRS: verificarea stării răspunsurilor de tip `Result`, nu a stării interne a claselor.



# Sprint Plan & Task Assignments week 9

## Obiectivul Sprintului (Sprint Goal)
Stabilizarea completă a backend-ului de pe `main` (toate cele 9 slice-uri și regulile de domeniu funcționale fără crash-uri), livrarea unui **frontend funcțional** (Auth + Catalog cu filtrare + Creare anunț cu **SuggestPrice AI live**) și introducerea unui flux strict de **Code Review + CI** înainte de merge în `main`.

> **Punct de plecare:** Se pornește de pe ultimul commit de pe `main`. Niciun cod nou nu se mai împinge direct pe `main` fără Pull Request și review.

---

## 1. Frontend — Auth, Pagina Principală & Filtrare + Code Review Gate (Luca)
*Focus: Baza aplicației web, autentificarea, catalogul de anunțuri cu filtre și procesul de calitate pe Git.*

- [ ] **Proces de Code Review & Quality Gate (Înainte de Push/Merge):**
  - Activare **Branch Protection** pe `main` (fără direct push, obligatoriu Pull Request cu Approval).
  - Configurare **GitHub Actions CI** (`.github/workflows/ci.yml`) care rulează automat `dotnet build` + `dotnet test` și build-ul de front la fiecare PR.
  - Adăugare `.github/pull_request_template.md` și convenție de branch-uri (`fix/...`, `feat/...`).
- [ ] **Autentificare (Login & Register):**
  - Pagini de **Register** (conectat la `CreateMember`) și **Login** (gestionare sesiune/utilizator curent în aplicație + stare de *logged in* în Navbar).
  - Validări pe formulare și afișarea mesajelor de eroare (`ProblemDetails`) venite din backend.
- [ ] **Pagina Principală de Anunțuri (Catalog) + Filtrări:**
  - Conectare la `GET /api/listings` cu afișare carduri (titlu, categorie, condiție `New`/`Good`/`Worn`, preț, status).
  - **Filtrări live:** Filtru pe **categorie**, **interval de preț** (min–max), **condiție** și **căutare după titlu**.
- [ ] **Detalii Anunț & Flux Rezervare:**
  - Pagină de detalii (`GetListingById`) + buton de `ReserveListing` cu tratarea explicită a erorii `409 Conflict` (ex: mesaj clar *"Anunțul tocmai a fost rezervat de altcineva"*).

---

## 2. Integrare Completă AI (`SuggestPrice` — ML.NET) în Frontend & Demo Live (Alexandru Cocuț)
*Focus: Conectarea completă a modulului ML.NET la interfață.*

- [ ] **Formularul de Creare Anunț (`CreateListing` + `PublishListing`) cu AI Live:**
  - Construirea paginii de adăugare anunț (titlu, categorie, condiție `New`/`Good`/`Worn`, vechime produs în luni, preț cerut).
  - Integrarea butonului **"Sugerează preț cu AI"** conectat la `POST /api/listings/price-suggestion`.
- [ ] **UX specific cerinței ML.NET:**
  - Afișarea clară a **prețului sugerat** împreună cu **intervalul estimativ (`± RMSE`)**.
  - **Decizia rămâne la vânzător:** Prețul sugerat **nu** se aplică automat — utilizatorul are un buton explicit *"Aplică prețul sugerat"* sau poate introduce manual orice altă sumă.
  - Gestionarea cazurilor limită în UI: indicator de încărcare (*loading*), validare câmpuri necesare pentru predicție, mesaj pentru **Cold Start** (categorie fără vânzări anterioare) sau eroare de API.
- [ ] **Verificare & Documentare Model ML.NET :**
  - Verificarea încărcării `price-model.zip` la pornirea API-ului și a scriptului/tool-ului de `Train` (FastTree).
  - Afișarea (sau documentarea clară în `README.md`) a metricilor de evaluare **MAE** și **R²** pe setul de test comparativ cu baseline-ul (media pe categorie), marcând explicit datele sintetice și discutând *cold start* / *overfitting*.
- [ ] **Mini-panou "Rezervările mele" (`GetMyReservations` + `CancelReservation` / `ConfirmSale`):**
  - O pagină simplă unde utilizatorul vede rezervările active (cu timpul rămas din cele 48h) și poate da Cancel sau Confirm Sale, pentru a închide ciclul complet al unui anunț la demo.

---


## 3. Backend — Rezervări, Securitate, Repository-uri & Gestionarea Erorilor (Vlad Bulgarescu)
*Focus: Fiabilitatea backend-ului: rezervări robuste (inclusiv la concurență), autentificare/autorizare corectă, teste reale pe baza de date și răspunsuri de eroare consecvente.*

- [ ] **Îmbunătățirea sistemului de rezervări** *(prioritate critică — rezervările sunt una dintre cele mai importante funcționalități ale unui marketplace)*:
  - Verificat și testat:
    - rezervarea unui anunț disponibil;
    - imposibilitatea rezervării unui anunț deja rezervat;
    - anularea unei rezervări;
    - expirarea automată a rezervărilor;
    - confirmarea vânzării;
    - împiedicarea rezervării propriului anunț;
    - comportamentul când două persoane încearcă simultan să rezerve același anunț;
    - tranzițiile invalide între stările rezervării.
  - În special: verificarea dacă operațiile concurente sunt protejate **și în baza de date**, nu doar în codul aplicației.
- [ ] **Îmbunătățirea autentificării și securității:**
  - Verificat:
    - hash-uirea parolelor cu un algoritm adecvat;
    - verificarea parolei fără stocarea parolei în clar;
    - expirarea și validarea tokenurilor;
    - autorizarea operațiilor în funcție de utilizator;
    - protejarea endpointurilor care modifică anunțuri sau rezervări;
    - validarea și normalizarea adreselor de email;
    - protejarea împotriva accesului la resursele altui utilizator.
  - **Notă importantă:** autentificarea și autorizarea sunt lucruri diferite. Faptul că un utilizator este autentificat nu înseamnă că are dreptul să modifice orice anunț.
- [ ] **Îmbunătățirea repository-urilor și a bazei de date:**
  - Raportul de coverage arată acoperire redusă pentru:
    - `EfListingRepository` – 13,7%;
    - `EfMemberRepository` – 16,3%;
    - `EfReservationRepository` – 0%;
    - `DbContextExtensions` – 21,7%.
  - Adăugare teste **SQLite reale** pentru:
    - CRUD complet;
    - relațiile dintre Member, Listing și Reservation;
    - constrângerile de integritate;
    - ștergerea entităților cu relații;
    - tranzacții;
    - concurență;
    - comportamentul când nu există rezultate.
  - Verificarea faptului că operațiile care modifică mai multe entități sunt tranzacționale.
- [ ] **Îmbunătățirea validării și gestionării erorilor:**
  - Comportament consecvent pentru:
    - ID-uri invalide;
    - câmpuri obligatorii lipsă;
    - prețuri negative sau invalide;
    - email duplicat;
    - utilizator inexistent;
    - anunț inexistent;
    - rezervare expirată;
    - conflicte de concurență.
  - API-ul returnează coduri HTTP corecte și mesaje de eroare clare (`ProblemDetails`), **fără** a expune detalii interne sau stack trace-uri.

---

## Definition of Done (DoD)
Un task este considerat **Finalizat** doar dacă:
1. Este pe un branch separat și trece automat de CI (`dotnet build` + `dotnet test` + build frontend).
2. A primit **Approval** prin Pull Request pe GitHub.
3. A fost verificat end-to-end (fără erori 500 în backend și fără erori în consola browser-ului).



