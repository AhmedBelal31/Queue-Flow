# QueueFlow API

> **Live Web App (Vercel):** [queue-flow-eg.vercel.app](https://queue-flow-eg.vercel.app) · **Live API Docs (Scalar):** [queueflow-api.runasp.net/scalar/v1](https://queueflow-api.runasp.net/scalar/v1) · **Health:** [queueflow-api.runasp.net/health](https://queueflow-api.runasp.net/health)

![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4)
![EF Core](https://img.shields.io/badge/EF%20Core-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![OpenAPI](https://img.shields.io/badge/Docs-Scalar%20OpenAPI-000000)
![API Version](https://img.shields.io/badge/API-v1-2EA44F)

**QueueFlow** is a production-oriented **Queue & Appointment Management REST API** built with **ASP.NET Core** and **Entity Framework Core**. It enables service providers (clinics, salons, service centers) to manage their business profile, staff, services, weekly working hours, official holidays, daily queues, and real-time queue tickets with optimistic concurrency control.

---

## Key Highlights

- **Feature-Based Architecture** — Clean, modular vertical-slice folder structure (`Features/<Feature>/`) with shared infrastructure under `Common/`.
- **JWT Authentication & Role/Ownership Authorization** — Supports `Customer`, `Provider`, and `Employee` roles with resource-ownership enforcement (`actorId` claim).
- **Optimistic Concurrency (`RowVersion` + Retry)** — Prevents double ticket numbers and duplicate `Call Next` calls under concurrent requests, backed by SQL Server composite unique indexes.
- **Background Worker (`BackgroundService`)** — Automatically closes past-date queues, expires unserved waiting tickets, and marks timed-out `Called` tickets as `NoShow` using each provider's dynamic `NoShowTimeoutMinutes`.
- **API Versioning (`v1`)** — URL segment versioning (`/api/v1/...`) powered by `Asp.Versioning.Mvc`.
- **Interactive Scalar Documentation** — Full OpenAPI v1 documentation with Bearer JWT support at `/scalar/v1`.
- **Unified Responses & Error Handling** — Consistent `ApiResponse<T>` envelope, RFC 9110 `ProblemDetails` global exception handling, FluentValidation pipeline, and Serilog structured logging with Correlation IDs.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core (.NET 11) |
| ORM & Database | Entity Framework Core + SQL Server |
| Authentication | JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`) + `PasswordHasher<User>` |
| Validation | FluentValidation + custom `ValidationFilter` |
| API Versioning | `Asp.Versioning.Mvc` + `Asp.Versioning.Mvc.ApiExplorer` |
| Documentation | `Microsoft.AspNetCore.OpenApi` + `Scalar.AspNetCore` |
| Logging | Serilog (Console + Rolling Daily File) + Correlation ID Middleware |

---

## Project Structure

```text
QueueFlow/
├── Common/
│   ├── Data/                  # QueueFlowDbContext, DatabaseExceptionMapper, DbSeeder
│   ├── DependencyInjection/   # Centralized service, JWT, Versioning, and OpenAPI setup
│   ├── Exceptions/            # AppException hierarchy + GlobalExceptionHandler
│   ├── Extensions/            # ClaimsPrincipalExtensions (GetUserId, GetActorId, GetRole)
│   ├── Filters/               # ValidationFilter, ApiResponseFilter
│   ├── Middleware/            # CorrelationIdMiddleware
│   └── Responses/             # ApiResponse<T>, PagedResponse<T>
├── Features/
│   ├── Auth/                  # User, UserRole, Register/Login/Me, JwtTokenService
│   ├── Providers/             # Provider CRUD, pagination, search, sorting, ownership checks
│   ├── Employees/             # Staff management + automatic Employee login provisioning
│   ├── Services/              # Provider service catalog (pricing & duration)
│   ├── WorkingHours/          # Weekly schedule (Saturday–Friday) with Upsert
│   ├── Holidays/              # Official & exceptional holiday dates
│   ├── Queues/                # Daily service queues with Holiday & WorkingHours validation
│   ├── Tickets/               # CustomerTicketService, StaffTicketService, TicketExpirationService
│   ├── Customers/             # Customer entity & configuration
│   └── Appointments/          # Appointment entity & configuration (upcoming endpoints)
├── Migrations/                # EF Core database migrations
└── Program.cs
```

---

## Architecture & Domain Diagrams

### 1. Database Entity Relationship Diagram (ERD)

```mermaid
erDiagram
    Users ||--o| Customers : "1:1"
    Users ||--o| Providers : "1:1"
    Users ||--o| Employees : "1:0..1"

    Providers ||--o{ Employees : "has many"
    Providers ||--o{ Services : "offers"
    Providers ||--o{ WorkingHours : "weekly schedule"
    Providers ||--o{ ProviderHolidays : "exceptions"
    Providers ||--o{ Queues : "opens daily"

    Services ||--o{ Queues : "has daily queues"
    Services ||--o{ Appointments : "booked for"

    Queues ||--o{ QueueTickets : "issues"
    Customers ||--o{ QueueTickets : "holds"
    Employees ||--o{ QueueTickets : "serves"
    Customers ||--o{ Appointments : "books"
    Employees ||--o{ Appointments : "serves"
```

### 2. Authentication & Request Pipeline

```mermaid
flowchart LR
    Client["Client / Scalar"] -->|"Authorization: Bearer JWT"| Corr["CorrelationIdMiddleware"]
    Corr --> Ex["GlobalExceptionHandler"]
    Ex --> AuthN["UseAuthentication (Validate JWT)"]
    AuthN --> AuthZ["UseAuthorization (Role Check)"]
    AuthZ --> Val["ValidationFilter (FluentValidation)"]
    Val --> Ctrl["Controller (Ownership Check)"]
    Ctrl --> Svc["Feature Service + EF Core"]
    Svc --> Wrap["ApiResponseFilter (ApiResponse&lt;T&gt;)"]
    Wrap --> Client
```

### 3. Ticket State Machine

```mermaid
stateDiagram-v2
    [*] --> Waiting : Customer joins queue
    Waiting --> Cancelled : Customer cancels
    Waiting --> Expired : Queue date passes (BackgroundService)
    Waiting --> Called : Staff calls next (RowVersion)
    Called --> NoShow : Timeout exceeded (BackgroundService) or Staff marks NoShow
    Called --> InProgress : Staff starts service
    InProgress --> InProgress : Staff reassigns to free employee
    InProgress --> Completed : Staff completes service
    InProgress --> NoShow : Staff marks NoShow
    Completed --> [*]
    Cancelled --> [*]
    NoShow --> [*]
    Expired --> [*]
```

---

## Features Documentation

### 1. Authentication & Authorization (`Features/Auth`)
- Unified `Users` table storing normalized `Email`, salted PBKDF2 `PasswordHash`, `Role` (`Customer`, `Provider`, `Employee`), and `IsActive`.
- JWT tokens carry `sub` (`UserId`), `email`, `role`, and `actorId` (`CustomerId`, `ProviderId`, or `EmployeeId`).
- Resource ownership checks ensure providers can only modify their own resources and customers can only cancel their own tickets.

### 2. Providers (`Features/Providers`)
- Full CRUD with pagination (`PagedResponse<T>`), full-text search, active status filtering, and sorting.
- Configurable `NoShowTimeoutMinutes` (default: `2` minutes) per provider.

### 3. Employees (`Features/Employees`)
- Providers create employees with an associated `User` login account (`Role = Employee`).
- Deactivating an employee automatically disables their login (`User.IsActive = false`).

### 4. Services (`Features/Services`)
- Each provider manages their service catalog (`Name`, `Description`, `Price`, `DurationInMinutes`, `IsActive`).
- `DurationInMinutes` is used to calculate estimated queue wait times.

### 5. Working Hours (`Features/WorkingHours`) & Holidays (`Features/Holidays`)
- Weekly schedule stored per `(ProviderId, DayOfWeek)` with a composite unique index, returned ordered **Saturday → Friday**.
- Official/exceptional holidays stored per `(ProviderId, Date)` with a composite unique index.
- **Priority rule:** Holidays are always checked before weekly `WorkingHours`.

### 6. Daily Queues (`Features/Queues`)
- One queue per `(ProviderId, ServiceId, QueueDate)` enforced by a composite unique index.
- Validates that the requested date is neither a `ProviderHoliday` nor a closed `WorkingHour`.
- Supports `Open`, `Paused`, and `Closed` statuses manageable by both `Provider` and `Employee`.

### 7. Queue Tickets (`Features/Tickets`)
- Split cleanly by responsibility:
  - `CustomerTicketService`: `JoinQueue` (with `Queue.RowVersion` + retry loop), `GetMyTickets` (with `PeopleAhead` & `EstimatedWaitMinutes`), `Cancel`.
  - `StaffTicketService`: `CallNext` (with `QueueTicket.RowVersion` + retry loop), `Start`, `Complete`, `MarkNoShow`, `Reassign` (verifies target employee is active and currently free).
  - `TicketExpirationService` (`BackgroundService`): runs every minute via `PeriodicTimer` to close past queues, expire remaining `Waiting` tickets, and auto-mark timed-out `Called` tickets as `NoShow`.

---

## API Reference (`v1`)

| Feature | Method | Endpoint | Access | Description |
|---|---|---|---|---|
| **Auth** | `POST` | `/api/v1/auth/register/customer` | Public | Register a new customer |
| **Auth** | `POST` | `/api/v1/auth/register/provider` | Public | Register a new provider |
| **Auth** | `POST` | `/api/v1/auth/login` | Public | Login for any role |
| **Auth** | `GET` | `/api/v1/auth/me` | Authenticated | Get current user profile |
| **Providers** | `GET` | `/api/v1/providers` | Authenticated | List providers (paged, search, sort) |
| **Providers** | `GET` | `/api/v1/providers/{id}` | Authenticated | Get provider by ID |
| **Providers** | `POST` | `/api/v1/providers` | `Provider` | Create provider |
| **Providers** | `PUT` | `/api/v1/providers/{id}` | `Provider` (Owner) | Update own provider |
| **Providers** | `DELETE` | `/api/v1/providers/{id}` | `Provider` (Owner) | Delete own provider |
| **Employees** | `POST` | `/api/v1/employees` | `Provider` | Add employee + login account |
| **Employees** | `GET` | `/api/v1/employees` | `Provider` | List provider employees |
| **Employees** | `GET` | `/api/v1/employees/{id}` | `Provider` | Get employee by ID |
| **Employees** | `PUT` | `/api/v1/employees/{id}` | `Provider` | Update employee |
| **Employees** | `DELETE` | `/api/v1/employees/{id}` | `Provider` | Delete employee + user |
| **Services** | `POST` | `/api/v1/services` | `Provider` | Create service |
| **Services** | `GET` | `/api/v1/services/provider/{providerId}` | Authenticated | List provider services |
| **Services** | `GET` | `/api/v1/services/{id}` | Authenticated | Get service by ID |
| **Services** | `PUT` | `/api/v1/services/{id}` | `Provider` | Update own service |
| **Services** | `DELETE` | `/api/v1/services/{id}` | `Provider` | Delete own service |
| **Working Hours** | `GET` | `/api/v1/working-hours/provider/{providerId}` | Authenticated | Get weekly schedule (Sat–Fri) |
| **Working Hours** | `PUT` | `/api/v1/working-hours` | `Provider` | Upsert weekly schedule |
| **Holidays** | `POST` | `/api/v1/holidays` | `Provider` | Add holiday date |
| **Holidays** | `GET` | `/api/v1/holidays/provider/{providerId}` | Authenticated | List provider holidays |
| **Holidays** | `DELETE` | `/api/v1/holidays/{id}` | `Provider` | Delete holiday |
| **Queues** | `POST` | `/api/v1/queues` | `Provider` | Create daily queue |
| **Queues** | `GET` | `/api/v1/queues/provider/{providerId}` | Authenticated | List provider queues |
| **Queues** | `GET` | `/api/v1/queues/{id}` | Authenticated | Get queue by ID |
| **Queues** | `PATCH` | `/api/v1/queues/{id}/status` | `Provider, Employee` | Open / Pause / Close queue |
| **Queues** | `DELETE` | `/api/v1/queues/{id}` | `Provider` | Delete queue |
| **Tickets** | `POST` | `/api/v1/tickets/join/{queueId}` | `Customer` | Join queue & issue ticket |
| **Tickets** | `GET` | `/api/v1/tickets/my` | `Customer` | View my tickets & wait estimate |
| **Tickets** | `PATCH` | `/api/v1/tickets/{id}/cancel` | `Customer` | Cancel waiting ticket |
| **Tickets** | `POST` | `/api/v1/tickets/call-next/{queueId}` | `Provider, Employee` | Call next waiting ticket |
| **Tickets** | `PATCH` | `/api/v1/tickets/{id}/start` | `Provider, Employee` | Start serving called ticket |
| **Tickets** | `PATCH` | `/api/v1/tickets/{id}/complete` | `Provider, Employee` | Complete in-progress ticket |
| **Tickets** | `PATCH` | `/api/v1/tickets/{id}/no-show` | `Provider, Employee` | Mark ticket as NoShow |
| **Tickets** | `PATCH` | `/api/v1/tickets/{id}/reassign` | `Provider, Employee` | Reassign ticket to free employee |
| **Appointments** | `GET` | `/api/v1/appointments/available-slots` | Authenticated | Get available booking slots |
| **Appointments** | `POST` | `/api/v1/appointments` | `Customer` | Hold appointment slot (3 min) |
| **Appointments** | `PATCH` | `/api/v1/appointments/{id}/confirm` | `Customer` | Confirm held appointment |
| **Appointments** | `PATCH` | `/api/v1/appointments/{id}/cancel` | `Customer` | Cancel own appointment |
| **Appointments** | `GET` | `/api/v1/appointments/my` | `Customer` | List my appointments |
| **Appointments** | `GET` | `/api/v1/appointments/provider` | `Provider, Employee` | List provider appointments |
| **Appointments** | `PATCH` | `/api/v1/appointments/{id}/status` | `Provider, Employee` | Update appointment status |
| **Notifications** | `GET` | `/api/v1/notifications` | Authenticated | Get my notifications |
| **Notifications** | `PATCH` | `/api/v1/notifications/{id}/read` | Authenticated | Mark notification as read |
| **Notifications** | `POST` | `/api/v1/notifications/device-token` | Authenticated | Register FCM device token |
| **Notifications** | `DELETE` | `/api/v1/notifications/device-token` | Authenticated | Remove FCM device token |
| **Notifications** | `WS` | `/hubs/queue` | Authenticated | SignalR real-time hub |
| **Dashboard** | `GET` | `/api/v1/dashboard/summary` | `Provider` | Provider analytics & KPIs |

---

## Getting Started

### Prerequisites
- .NET 11 SDK
- SQL Server / SQL Server Express

### Setup & Run
```bash
# 1. Clone the repository
git clone https://github.com/AhmedBelal31/Queue-Flow.git
cd Queue-Flow

# 2. Apply EF Core migrations
dotnet ef database update

# 3. Run the API
dotnet run
```

Open Scalar API Reference in your browser:
- `http://localhost:5133/scalar/v1`

### Seeded Development Accounts
In `Development` mode, `DbSeeder` automatically populates realistic sample data once. All seeded accounts use password **`Password123!`**:

| Role | Email | Notes |
|---|---|---|
| Provider | `alnoor@queueflow.com` | Al-Noor Dental Clinic (Friday off) |
| Provider | `stylecraft@queueflow.com` | Style Craft Barbershop (Fri & Sat off) |
| Employee | `dr.sara@queueflow.com` | Senior Dentist (Al-Noor) |
| Employee | `dr.omar@queueflow.com` | Orthodontist (Al-Noor) |
| Employee | `karim@queueflow.com` | Master Barber (Style Craft) |
| Customer | `ahmed@queueflow.com` | Sample customer |
| Customer | `mona@queueflow.com` | Sample customer |

---

## Roadmap

- [x] Authentication (JWT) & Role/Ownership Authorization
- [x] Providers, Employees & Services Management
- [x] Working Hours & Official Holidays
- [x] API Versioning (`v1`) & Scalar OpenAPI Documentation
- [x] Daily Queue Management & Queue Tickets (Optimistic Concurrency + Auto-Expiration)
- [x] Appointments Booking & Scheduling (3-min Hold + Filtered Unique Index)
- [x] Real-time Notifications (SignalR Hub + Firebase FCM + In-App)
- [x] Provider Dashboard & Analytics + CORS
- [x] Production Hardening (`/health` HealthChecks, IP Rate Limiting, Configurable CORS)
- [x] Angular 20 + Tailwind CSS v4 Frontend (`QueueFlow.Web`) with EN/AR RTL Localization

---

## Frontend — `QueueFlow.Web` (Angular 20 + Tailwind CSS v4)

Located in [`QueueFlow.Web/`](./QueueFlow.Web), built with **Standalone Components, Signals, `OnPush`, `inject()`**, and a **Warm Editorial** design system (`#FBF9F5` Ivory, `#1B4332` Forest Green, `#D96B43` Terracotta) with full **English & Egyptian Arabic (RTL/LTR)** switching.

### Run Frontend Locally
```bash
cd QueueFlow.Web
npm install
npm start
# Open http://localhost:4200
```

### Deployment (MonsterASP.NET + Vercel)
1. **Backend (MonsterASP.NET):**
   - Publish with `dotnet publish -c Release` and upload to MonsterASP.
   - Configure `ConnectionStrings__DefaultConnection`, `Jwt__Key`, and `Cors__AllowedOrigins__0` (`https://your-app.vercel.app`) in MonsterASP environment settings.
   - Verify health at `https://your-api.runasp.net/health`.
2. **Frontend (Vercel):**
   - Update `QueueFlow.Web/src/environments/environment.prod.ts` with your MonsterASP API & SignalR Hub URLs.
   - Import the repo on **Vercel** with Root Directory set to `QueueFlow.Web` (`vercel.json` handles SPA rewrites automatically).
