# CampusMarket 

## Team
* Covalciuc Luca Mihnea
* Bulgarescu Vlad Iulian
* Cocuț Alexandru-Emanuel
* Miron Andrei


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
| **POST** | `/api/reservations/{id}/cancel` | Cancel reservation | **403**: Not the buyer who made it.<br>400: Reservation already expired. |
| **POST** | `/api/listings/{id}/confirm-sale` | Mark listing as Sold | **403**: Not the seller.<br>400: Item is not reserved. |
| **GET** | `/api/members/{id}/reservations`| View my reservations| 404: Member not found. |
| **POST** | `/api/listings/price-suggestion`| Get AI suggested price | *Planned (sprint 5-6), not implemented yet.* |

---

## 9. AI Module: Price Suggestion (ML.NET)

We built a Machine Learning regression module using ML.NET and the `FastTree` algorithm (`Microsoft.ML.FastTree`) to predict fair market prices for second-hand items.

### Features & Label
* **Features:** `Category`, `Condition`, `AgeInMonths` (product age), `ListPrice` (original asking price).
* **Label:** `SoldPrice` (actual price the item sold for).

### Dataset (Phase 1: Synthetic Data)
* **Dataset file:** `CampusMarket.Trainer/data/synthetic_sales.csv` (**clearly marked as SYNTHETIC data**).
* Initial training uses simulated sales to establish the training pipeline until enough real campus transactions reach `Status = Sold`.
* Future retraining will query real historical sales from the database where `Status == ListingStatus.Sold`.

### Standalone Trainer Tool (`CampusMarket.Trainer`)
* A dedicated console tool trains the pipeline and exports `price-model.zip` along with `model-metadata.json`.
* **How to run the trainer:**
  ```bash
  dotnet run --project CampusMarket.Trainer/CampusMarket.Trainer.csproj
  ```

### Evaluation & Trivial Baseline
The model is evaluated on a held-out 20% test set against a **Trivial Baseline** (the average sold price per category):

| Model | MAE | RMSE | R² |
| :--- | :--- | :--- | :--- |
| **FastTree Regression** | **~18.29** | **~49.06** | **~0.98** |
| **Trivial Baseline (Avg / Category)** | ~116.78 | ~224.89 | ~0.58 |

*FastTree significantly outperforms the naive category average by over 80% lower Mean Absolute Error.*

### Pitfalls & Design Discussion
1. **Cold Start:** If a seller requests a price suggestion for a brand-new or rare category with zero prior sales, the model cannot reliably generalize. In production, the system falls back to category-level heuristics or general campus depreciation curves.
2. **Synthetic Data Bias:** Synthetic data inherently reflects the mathematical generator rules used to create it, risking that the model learns the generator's formula rather than real campus negotiation psychology.
3. **Overfitting on Small Sets:** If trained on too few sales samples, decision tree algorithms like FastTree risk memorizing individual listings. Regularization parameters (`MinimumExampleCountPerLeaf = 10`, `NumberOfLeaves = 20`) are applied to maintain generalization.
4. **Seller Decision:** The AI suggestion (along with the $\pm\text{RMSE}$ confidence range) is strictly advisory. The seller retains full control and final decision over the listing price.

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


---

## 1. Frontend — Auth, Pagina Principală & Filtrare + Code Review Gate (Luca)
*Focus: Baza aplicației web, autentificarea, catalogul de anunțuri cu filtre.*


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

---


## 3. Backend — Rezervări, Securitate, Repository-uri & Gestionarea Erorilor (Vlad Bulgarescu)
*Focus: Fiabilitatea backend-ului: rezervări robuste (inclusiv la concurență), autentificare/autorizare corectă, teste reale pe baza de date și răspunsuri de eroare consecvente.*

- [x] **Îmbunătățirea sistemului de rezervări** *(prioritate critică — rezervările sunt una dintre cele mai importante funcționalități ale unui marketplace)*:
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
- [x] **Îmbunătățirea autentificării și securității:**
  - Verificat:
    - hash-uirea parolelor cu un algoritm adecvat;
    - verificarea parolei fără stocarea parolei în clar;
    - expirarea și validarea tokenurilor;
    - autorizarea operațiilor în funcție de utilizator;
    - protejarea endpointurilor care modifică anunțuri sau rezervări;
    - validarea și normalizarea adreselor de email;
    - protejarea împotriva accesului la resursele altui utilizator.
  - **Notă importantă:** autentificarea și autorizarea sunt lucruri diferite. Faptul că un utilizator este autentificat nu înseamnă că are dreptul să modifice orice anunț.
- [x] **Îmbunătățirea repository-urilor și a bazei de date:**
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
- [x] **Îmbunătățirea validării și gestionării erorilor:**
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

---

## 3. Panoul "Rezervările mele" + Proba de Concurență (Andrei Miron)
*Focus: închiderea ciclului unui anunț în frontend și dovada executabilă a "Hard Rule"-ului.*

- [x] **Fix de integrare rute:** `reservations` era pe `/api/reservations`, în timp ce `listings`/`members` sunt pe `/api/v1/...`. Aliniat la `/api/v1/reservations` ca frontend-ul (cu `VITE_API_BASE_URL=.../api/v1`) să nu primească 404 la Cancel.
- [x] **Frontend — pagina "Rezervările mele" (`/my-reservations`):**
  - Listă rezervări active cu **timpul rămas din cele 48h** (reîmprospătat la fiecare minut), plus un istoric pentru rezervările Cancelled/Expired/Completed.
  - Buton **Anulează rezervarea** (`POST /reservations/{id}/cancel`) și, pentru vânzător, **Confirmă vânzarea** (`POST /listings/{id}/confirm-sale`), cu tratarea 409/400.
  - Link în Navbar vizibil doar după autentificare; ruta adăugată în router.
- [x] **Setup frontend ↔ backend:** `.env` (ignored de git) + `.env.example` versionat cu `VITE_API_BASE_URL=http://localhost:5253/api/v1`.
- [x] **Proba "Hard Rule" (executabilă):** teste în `tests/CampusMarket.Tests/Infrastructure/ReserveListingConcurrencyTests.cs` care dovedesc ambele linii de apărare — indexul parțial unic (o singură rezervare `Active` per anunț) și tokenul `Version` (al doilea writer cu versiune învechită primește `ConcurrencyConflictException` → 409). Plus un test end-to-end prin `WebApplicationFactory` (`tests/CampusMarket.IntegrationTests`) cu 8 cumpărători simultani → exact 1 succes, restul 409.
- [x] **Demo:** `demo_concurrency.http` declanșează cursa manual (1× 200, restul 409) pentru prezentare.
- [x] **Autorizare de ownership pe acțiuni (regulă de domeniu lipsă):** endpointurile cereau doar login, dar nu verificau *cine* ești față de resursă. Acum:
  - `ConfirmSale` verifică `listing.SellerId == utilizatorul curent` → altfel **403 Forbidden** (doar vânzătorul confirmă vânzarea).
  - `CancelReservation` verifică `reservation.BuyerId == utilizatorul curent` → altfel **403** (doar cumpărătorul își anulează rezervarea).
  - Id-ul curent e extras din claim-ul JWT (`sub`/`NameIdentifier`) via `ClaimsPrincipalExtensions.GetMemberId()`; `Result`/`ProblemResults` au acum și `Forbidden` (403). Teste unitare pentru succes + 403 + not-found.

> Notă: testul prin `WebApplicationFactory` nu a putut fi rulat local din cauza unei politici Application Control pe mașina de dezvoltare care blochează DLL-ul `Mvc.Testing`; rulează în CI. Proba la nivel de repository (SQLite real, in-memory) trece local: **120/120 teste verzi**.

- [x] **Fix build frontend (`npm run build`):** lipsea `frontend/src/vite-env.d.ts`, așa că `tsc` nu cunoștea tipul lui `import.meta.env` și pica cu `TS2339: Property 'env' does not exist on type 'ImportMeta'`. Fișierul declară acum `vite/client` și tipul lui `VITE_API_BASE_URL`, iar build-ul de frontend trece — cerință din DoD pentru CI.
- [x] **Verificare end-to-end (manuală, prin API):** fluxul complet a fost rulat pe backend live (`http://localhost:5253`): register → login → create+publish listing → reserve → my-reservations → cancel/confirm. Confirmat: vânzătorul nu-și poate rezerva propriul anunț (**409**), anunțul trece `Active → Reserved → Sold`, `GetMyReservations` întoarce `expiresAt` (48h), non-buyer la cancel → **403**, non-seller la confirm-sale → **403**. Backend: `dotnet build` curat, `dotnet test` **126/126**.


---

# Sprint Plan & Task Assignments week 10

---

## 1. Frontend — Redesign UI, Landing Page & Poze pe Anunțuri (Covalciuc Luca)
*Focus: Îmbunătățirea aspectului vizual al aplicației, pagina de start și suportul pentru imagini la anunțuri.*

- [ ] **Redesign Frontend (UI/UX):**
  - Refacerea designului general al interfeței pentru un aspect mai modern, coerent și ușor de utilizat.
- [ ] **Landing Page (Home Page):**
  - Construirea paginii de întâmpinare (`Home`), separată de catalogul de anunțuri, cu prezentarea platformei și navigare rapidă către acțiunile principale.
- [ ] **Adăugare Poze pe Anunț:**
  - Extinderea paginii de creare/adăugare anunț (și a afișării acestora) cu posibilitatea de a încărca și atașa poze produselor.

---

## 2. Profil Utilizator & Pagina "Anunțurile mele" (Alexandru Cocuț)
*Focus: Gestionarea datelor contului și vizualizarea centralizată a propriilor anunțuri.*

- [ ] **Pagina de Profil (Editare Cont):**
  - Pagină dedicată utilizatorului autentificat pentru vizualizarea și editarea datelor contului (ex: nume, email, parolă), conectată la backend (`UpdateMember`).
- [ ] **Pagina "Anunțurile mele" (`My Listings`):**
  - Pagină dedicată pentru utilizatorul logat, cu structură și filtrare aproape identice cu pagina principală de catalog, dar care afișează exclusiv anunțurile deținute (*owned*) de utilizatorul curent.

---

## 3. Taskuri Neatribuite (De preluat de restul echipei)
*Focus: Funcționalități rămase din planul săptămânii 10, disponibile pentru ceilalți membri.*

- [ ] **Chat Vânzător – Cumpărător:**
  - Implementarea unui sistem de mesagerie/chat între vânzător și cumpărător.
- [ ] **Dashboard Anunțuri — Separare Rezervate vs. Publicate & Acces Chat:**
  - Separarea clară în dashboard între anunțurile rezervate și cele publicate, cu posibilitatea de a intra direct de acolo în conversația vânzător–cumpărător (sau invers)
     

  ---
     
  # Sprint Plan & Task Assignments week 11

  ---

### Luca — Refactor .NET 11 (Core & Infrastructură) 
- [ ] Upgrade SDK și pachete NuGet la .NET 11
- [ ] Refactorizare strat `Domain`
- [ ] Refactorizare strat `Infrastructure` (EF Core, SQLite, Storage)
- [ ] Review & sync cu Alex pe toate modificările de refactor 

### Alex — Refactor .NET 11 (API & Teste) 
- [ ] Refactorizare `Features` (Endpoints, Handlers, DTOs)
- [ ] Actualizare și curățare `Program.cs`
- [ ] Verificare și adaptare teste automate (toate testele să treacă pe .NET 11)
- [ ] Review & sync cu Luca pe toate modificările de refactor 

### Andrei — Chat (Backend & Integrare API)
- [x] **Modelare entități și tabele SQLite pentru conversații și mesaje:** `Conversation` (ListingId, BuyerId, SellerId, CreatedAt) și `Message` (ConversationId, SenderId, Body, SentAt) în `Domain/Chat/`. Configurări EF în `Infrastructure/Sqlite/Configurations/` — index unic pe `(ListingId, BuyerId)` (o conversație per pereche), cascade delete pe mesaje, `ValueGeneratedNever` pe id-uri ca restul entităților.
- [x] **Endpoint-uri trimitere/citire mesaje + autorizare (doar participanții):** 4 vertical slices sub `Features/Chat/` — `StartConversation`, `SendMessage`, `GetMessages`, `GetMyConversations`. Autorizare pe ownership via `GetMemberId()` din JWT + `Conversation.IsParticipant(...)`: un neparticipant primește **403**; vânzătorul nu poate porni conversație pe propriul anunț (**400**); conversație inexistentă **404**. 11 teste unitare noi (succes + 403 + 404 + validare), suita completă **161/161 verde**.
- [x] **Comunicare în timp real:** **polling** pe `GetMessages` (contract stabil, testabil; upgrade opțional la SignalR fără a schimba contractul). Paginare cursor pe `before` + `pageSize` (1–100).
- [x] **Strat API în frontend (`chatApi.ts`) + documentarea structurii JSON:** `frontend/src/features/chat/api/chatApi.ts` + tipuri în `types/chat.types.ts` (reflectă 1:1 DTO-urile). Structura JSON documentată pentru Vlad în `docs/CHAT_API.md`; demo end-to-end în `demo_chat.http`.

> Rute: `POST /api/v1/chat/conversations` (start/get), `GET /api/v1/chat/conversations` (lista mea), `POST /api/v1/chat/conversations/{id}/messages` (trimite), `GET /api/v1/chat/conversations/{id}/messages?pageSize=&before=` (citește). Toate cer Bearer token.
>
> Notă build local: proiectul a fost urcat la **.NET 11** (refactor Luca/Alex); pe o mașină cu doar SDK .NET 10 nu compilează. Codul de chat a fost validat local prin retargetare temporară reversibilă la net10 (`dotnet build` curat, `dotnet test` **161/161**), apoi `.csproj`-urile au fost readuse la net11 fără diff. Pe .NET 11 SDK rulează direct.

### Vlad — Chat (Frontend UI) & Research AI
- [x] Componenta UI pentru lista de conversații (Tailwind CSS)
- [x] Componenta UI pentru fereastra de chat și bulele de mesaje
- [x] Integrare buton „Trimite mesaj” în pagina de detalii a anunțului
- [x] Research secțiune AI: pregătirea a 2–3 propuneri concrete și fezabile de extindere a funcționalităților AI din aplicație — vezi [`AI_PROPOSALS.md`](./AI_PROPOSALS.md)

---

## Ordine de execuție & Git Workflow

1. **Pasul 1:** Luca și Alex finalizează refactorizarea pe .NET 11 și fac merge în `main`.
2. **Pasul 2:** Andrei și Vlad își actualizează branch-urile cu ultimul `main`  înainte de a începe implementarea pentru Chat.
3. **Pasul 3:** Andrei publică structura DTO-urilor / `chatApi.ts`, iar Vlad leagă componentele UI de aceasta.

