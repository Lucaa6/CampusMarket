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
* We use a tool called `TimeProvider` to check the time, which makes it much easier to write tests for our code without relying on the system clock.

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

There is no authentication yet, so the caller identity travels in the request body (`buyerId`, `sellerId`, `memberId`). Errors use RFC 9457 problem details with a stable `code` field.

| Method | Endpoint | Body / query | Success | Errors we handle |
| :--- | :--- | :--- | :--- | :--- |
| **POST** | `/api/members` | `firstName, lastName, email` | 201 | 400: invalid data, **email already used**. |
| **POST** | `/api/listings` | `sellerId, title, category, condition, ageInMonths, askingPrice, currency?` | 201 | 400: bad category/title, negative price or age. 404: seller not found. |
| **PUT** | `/api/listings/{id}/publish` | `sellerId` | 200 | 404: item not found. 403: not the seller. 400: not a draft. 409: concurrent change. |
| **GET** | `/api/listings` | `category, minPrice, maxPrice, page=1, pageSize=20 (max 100)` | 200 | 400: invalid paging or price range. Empty list if nothing found. |
| **GET** | `/api/listings/{id}` | | 200 | 404: item not found. |
| **POST** | `/api/listings/{id}/reserve` | `buyerId, expectedVersion?` | 201 | **409**: version conflict or already reserved by someone else.<br>400: too many reservations, own listing, sold, not published.<br>404: listing or buyer not found. |
| **POST** | `/api/reservations/{id}/cancel` | `buyerId` | 200 | 400: already cancelled/completed or expired. 403: not the buyer. 404: not found. |
| **POST** | `/api/listings/{id}/confirm-sale` | `sellerId` | 200 | 400: item is not reserved, or the reservation expired. 403: not the seller. 404: not found. |
| **GET** | `/api/members/{id}/reservations` | | 200 | 404: member not found. Status is `Active`, `Cancelled`, `Completed` or `Expired`. |
| **POST** | `/api/listings/price-suggestion` | `category, condition, ageInMonths, listPrice` | 200 | 400: invalid input. **503**: AI model is down. |

**How the 409 works.** Every `Listing` and `Member` carries a `Version`. Repositories return copies, and the unit of work (`IUnitOfWork.Commit`) writes all changed aggregates atomically only if their stored `Version` still equals the one that was loaded; otherwise nothing is written and the handler returns a 409. A client can also send `expectedVersion` (the version it saw on `GET /api/listings/{id}`) to be rejected early.

**Expired reservations.** A reservation is live for 48h (`TimeProvider`). The listing goes back to `Active` when the next buyer tries to reserve it, and also from a background sweep every `Reservations:SweepIntervalSeconds` (default 60).

**Storage.** `Storage:Provider` in `appsettings.json` is `Sqlite` (EF Core, file `campusmarket.db`, created at startup with `EnsureCreated`, no migrations yet) or `InMemory` (used for quick experiments). With EF, `Version` is a concurrency token on `Listing` and `Member`; `EfUnitOfWork.Commit` runs a single `SaveChanges` and turns `DbUpdateConcurrencyException` into the same 409. Favorites are not mapped yet (not part of the 3-table schema).

**Running it.** `dotnet run` (http://localhost:5253). A Postman collection is in `postman/`; run it top to bottom.

**Tests.** `dotnet test` runs the xUnit project in `CampusMarket.Tests/`: handler and domain tests with a hand-written `FakeClock`, and `Persistence/SqliteConcurrencyTests` against real in-memory SQLite (two DbContexts on one connection stand in for two requests). The package versions in the test project are floating; pin them after the first restore.

---

## 9. AI Module (Price Suggestion)

We built an AI feature using ML.NET (FastTree model) to suggest prices for sellers.

* **What it looks at:** It checks the item's Category, Condition, Age, and the initial asking price.
* **What it tries to guess:** The actual price the item will sell for.
* **How we train it:** To suggest a price, the ML.NET model needs to look at historical sales. Since our application is brand new and the database is empty, we will write a script to generate a synthetic CSV file filled with simulated sales data. We will use a separate console tool to train the model on this CSV, which will output a price-model.zip file. Our main API will load this zip file at startup to make predictions. In the future, the model can be retrained using real items from our database that reach the 'Sold' status
* **Current state:** the endpoint and the `IPriceSuggester` port are in place. `Ai:Provider` in `appsettings.json` is `Fake` (a fixed, deterministic formula, marked `"source": "fake"`); any other value, including `MlNet`, answers 503 until the ML.NET implementation and the Train tool are added.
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
