# CampusStudy — Peer Tutoring & Study Session Portal

## What the App Does & Who Uses It
**CampusStudy** is an ASP.NET Core MVC and REST API web application for university peer-tutoring and study session scheduling.
- **Public Visitors:** Browse, search, filter by subject, and sort upcoming tutoring sessions, and view session room details.
- **Students (`Student` role):** Reserve seats in available tutoring sessions (with room capacity and duplicate-booking protection) and view or cancel their own reservations on **My Bookings**.
- **Administrators (`Admin` role):** Create, edit, and delete subjects, study rooms, and tutoring sessions via both the web interface and JWT-protected REST API endpoints.

---

## How to Run Locally
1. Clone this public repository and open `CampusStudy.sln` in Visual Studio 2022+.
2. Ensure SQL Server LocalDB is installed and verify the `DefaultConnection` string in `CampusStudy/appsettings.json`.
3. Open **Tools → NuGet Package Manager → Package Manager Console**, set **Default project** to `CampusStudy`, and apply the migrations and seed data:
   ```powershell
   Update-Database
   ```
4. Press **F5** (or run `dotnet run --project CampusStudy`) to start the application. Roles and test accounts are created automatically on startup.
5. To run the automated xUnit unit and integration tests, open **Test → Test Explorer** in Visual Studio and click **Run All Tests** (or run `dotnet test`).

---

## Test Accounts & Roles

| Role | Email | Password | Permissions |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@campusstudy.local` | `TestPassword123!` | Full CRUD on Subjects, StudyRooms, and TutoringSessions (MVC + JWT API), plus seat reservations. |
| **Student** | `student@campusstudy.local` | `TestPassword123!` | Search/sort sessions, reserve seats, and view/cancel only their own bookings on **My Bookings**. |

---

## API Endpoints

| Method | Endpoint | Auth | Status Codes & Behavior |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Public | Authenticates credentials and returns `{ "token": "..." }` (`200 OK`) or `401 Unauthorized`. |
| `GET` | `/api/sessions` | Public | Returns a JSON list of all tutoring sessions (`200 OK`). |
| `GET` | `/api/sessions/{id}` | Public | Returns a single tutoring session (`200 OK`) or `404 Not Found`. |
| `POST` | `/api/sessions` | JWT (`Admin`) | Creates a session (`201 Created`), `400 Bad Request`, `401/403`, or `409 Conflict` if the study room is already booked at that start time. |
| `PUT` | `/api/sessions/{id}` | JWT (`Admin`) | Updates a session (`204 No Content`), `400`, `401/403`, `404`, or `409`. |
| `DELETE` | `/api/sessions/{id}` | JWT (`Admin`) | Deletes a session (`204 No Content`), `401/403`, or `404`. |

---

## Architecture Notes: Service Lifetime Choice
- **`ISessionAnalyticsService` (`Scoped`):** Registered using `AddScoped<ISessionAnalyticsService, SessionAnalyticsService>()` because it depends on `AppDbContext`, which Entity Framework Core registers as `Scoped` by default. Choosing `Scoped` creates one service instance per HTTP request—preventing thread-safety and disposed-context errors that `Singleton` would cause, while avoiding redundant service instantiations within a single request that `Transient` would create.

---

## Deployment & Demo Video
- **IIS Deployment:** Published and hosted locally on Windows Internet Information Services (IIS) (`http://localhost:8000`) using the ASP.NET Core Windows Hosting Bundle and a shared SQL Server LocalDB instance.
- **Demo Video:** *[Insert link to your screen recording here]*

---

## Team Contributions
- **Daveion Stephens:** EF Core Data Layer & Core Sessions (`Subject`, `StudyRoom`, `TutoringSession`, `SessionBooking` models, `AppDbContext`, migrations, seed data, LINQ search/sort, `Include` vs. Lazy Loading, `FromSql` raw query, `ILogger` error handling, and `TutoringSession` CRUD views).
- **Shian Nugent:** Secondary Records, Views & Pipeline (`Subject` & `StudyRoom` CRUD forms, custom `[FutureDate]` validation attribute, shared `_Layout.cshtml`, `_SessionCard.cshtml` partial view, `CampusStats` ViewComponent, `TempData`/`ViewBag`, `RequestTimingMiddleware`, and `ApiExceptionFilter`).
- **Joshua Taylor:** Authentication, Roles & Student Bookings (ASP.NET Core Identity setup, `Student` & `Admin` roles seeded from `appsettings.json`, fallback `[Authorize]` policy, `[AllowAnonymous]` routes, and user-scoped **My Bookings** page).
- **Urel Pinnock:** JWT Web API, Services, Testing & Deployment (`SessionsApiController` & `AuthApiController` with DTOs and HTTP status codes, `TokenService`, `.http` collection, `ISessionAnalyticsService` DI service, xUnit unit + integration tests, and IIS deployment).
