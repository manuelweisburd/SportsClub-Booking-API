# Sports Club Booking API

RESTful Web API built with **.NET 10 (ASP.NET Core)** and **Entity Framework Core** for managing sports club memberships, court availability, and bookings.

## Key Features
* **Layered Architecture:** Separation of concerns using Controllers, Services (`IBookingService`), DTOs with data annotations, and EF Core models.
* **Business Logic & Validation:** Prevents overlapping court bookings within the same time range and automatically calculates total booking costs based on hourly rates.
* **Authentication & Security:** Stateless authentication implemented with **JWT (JSON Web Tokens)** protecting booking management endpoints.
* **Database & Migrations:** Relational data persistence using **SQLite** and Entity Framework Core Code-First migrations.
* **Interactive API Documentation:** Configured with OpenAPI and **Scalar** UI for endpoint testing.

## Tech Stack
* **Framework:** .NET 10 / ASP.NET Core Web API
* **ORM & Database:** Entity Framework Core + SQLite
* **Security:** JWT Bearer Authentication
* **Documentation:** OpenAPI / Scalar

## Getting Started

### Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Installation & Run
1. Clone the repository:
   ```bash
   git clone https://github.com/manuelweisburd/sports-club-booking-api.git

2. Navigate to the project folder and apply database migrations:
   ```bash
   cd SportsClubBookingAPI
   dotnet ef database update

3. Run the application:
   ```bash
   dotnet run
   ```
4. Open Scalar UI in your browser at `https://localhost:7063/scalar/v1`.

## API Endpoints Overview
* `POST /api/Auth/login` — Authenticates demo admin user (`admin` / `Club2026!`) and returns a JWT Bearer token.
* `GET /api/Courts` | `POST /api/Courts` — List and register sports courts.
* `GET /api/Members` | `POST /api/Members` — List and register club members.
* `GET /api/Bookings` | `POST /api/Bookings` | `PATCH /api/Bookings/{id}/cancel` — Protected endpoints (requires Bearer Token) to manage bookings.
