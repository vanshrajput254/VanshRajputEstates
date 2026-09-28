# Vansh Rajput Estates — Backend API

.NET 8 Web API, **Onion Architecture**, PostgreSQL. Replaces the earlier Firebase backend with a
fully self-hosted API — Auth (JWT), Projects (CRUD), Enquiries/Leads, Favorites.

## Architecture (Onion)

```
src/
  VanshRajputEstates.Domain/         ← Core. Entities, Enums, repository interfaces. No dependencies.
  VanshRajputEstates.Application/    ← Business logic, DTOs, service interfaces. Depends only on Domain.
  VanshRajputEstates.Infrastructure/ ← EF Core, PostgreSQL (Npgsql), ASP.NET Identity, JWT. Depends on Application.
  VanshRajputEstates.Api/            ← Controllers, Program.cs, appsettings. Depends on Application + Infrastructure.
```

Dependencies only point inward: `Api → Infrastructure → Application → Domain`. Domain and
Application never reference EF Core, PostgreSQL, or ASP.NET Core directly — they depend only on
abstractions (`IProjectRepository`, `IUnitOfWork`, `ITokenService`, etc.), which Infrastructure
implements. This is what makes it "Onion": you could swap PostgreSQL for SQL Server, or Identity
for something else, by only touching the Infrastructure layer.

## Important — this code wasn't build-tested here

This was written in a sandbox without .NET SDK or NuGet access, so I could not run `dotnet build`
against it. I reviewed it carefully, but if you hit a compile error, paste the exact message back
and I'll fix it immediately.

## Prerequisites

- **.NET 8 SDK** — you said this is already installed (`dotnet --version` should print `8.x`).
- **PostgreSQL** installed locally (with a `postgres` superuser and password you know) — since you
  chose to run it on your own machine. If you haven't installed it yet: download from
  [postgresql.org/download](https://www.postgresql.org/download/), run the installer, remember the
  password you set for the `postgres` user during setup.

## Setup — step by step

### 1. Create the database
Open **pgAdmin** (installed alongside PostgreSQL) or run in a terminal:
```bash
psql -U postgres
CREATE DATABASE vansh_rajput_estates;
\q
```

### 2. Update the connection string
Open `src/VanshRajputEstates.Api/appsettings.json` and update:
```json
"DefaultConnection": "Host=localhost;Port=5432;Database=vansh_rajput_estates;Username=postgres;Password=YOUR_ACTUAL_PASSWORD"
```

### 3. Set a real JWT secret and your admin email
In the same `appsettings.json`:
```json
"Jwt": { "Key": "paste a long random string here, 32+ characters" },
"AdminEmails": [ "your-real-email@example.com" ]
```
Whichever email you sign up with here automatically gets the "Admin" role.

### 4. Create the solution and restore packages
From the `VanshRajputEstates` folder:
```bash
dotnet new sln -n VanshRajputEstates
dotnet sln add src/VanshRajputEstates.Domain/VanshRajputEstates.Domain.csproj
dotnet sln add src/VanshRajputEstates.Application/VanshRajputEstates.Application.csproj
dotnet sln add src/VanshRajputEstates.Infrastructure/VanshRajputEstates.Infrastructure.csproj
dotnet sln add src/VanshRajputEstates.Api/VanshRajputEstates.Api.csproj
dotnet restore
```

### 5. Install the EF Core CLI tool (one-time, if you don't already have it)
```bash
dotnet tool install --global dotnet-ef
```

### 6. Create and apply the first migration
```bash
dotnet ef migrations add InitialCreate --project src/VanshRajputEstates.Infrastructure --startup-project src/VanshRajputEstates.Api
```
You don't need to run `dotnet ef database update` separately — `Program.cs` applies any pending
migrations automatically the first time the API starts.

### 7. Run it
```bash
dotnet run --project src/VanshRajputEstates.Api
```
Swagger UI opens automatically at something like `https://localhost:7080/swagger` — use it to try
every endpoint without needing the frontend yet.

### 8. Test the flow in Swagger
1. `POST /api/Auth/register` with your admin email → copy the `token` from the response.
2. Click **Authorize** (top right in Swagger), paste the token, click Authorize.
3. `POST /api/Projects/seed-demo-data` → loads the 6 demo projects into your database.
4. `GET /api/Projects` → confirm they're there.
5. `POST /api/Enquiries` (no auth needed) → simulates the public enquiry form.
6. `GET /api/Enquiries` (as admin) → see the lead you just created.

## API summary

| Endpoint | Auth | Purpose |
|---|---|---|
| `POST /api/Auth/register` | — | Create account, returns JWT |
| `POST /api/Auth/login` | — | Login, returns JWT |
| `GET /api/Projects` | — | List all projects |
| `GET /api/Projects/{slug}` | — | Single project |
| `POST /api/Projects` | Admin | Create project |
| `PUT /api/Projects/{slug}` | Admin | Update project |
| `DELETE /api/Projects/{slug}` | Admin | Delete project |
| `POST /api/Projects/seed-demo-data` | Admin | Load bundled demo data (once) |
| `POST /api/Enquiries` | — | Submit enquiry (public form) |
| `GET /api/Enquiries` | Admin | All leads |
| `GET /api/Enquiries/mine` | Logged in | Your own enquiries |
| `PUT /api/Enquiries/{id}/status` | Admin | Update lead status |
| `DELETE /api/Enquiries/{id}` | Admin | Delete a lead |
| `GET /api/Favorites` | Logged in | Your favorited project slugs |
| `POST /api/Favorites/{slug}/toggle` | Logged in | Add/remove a favorite |

## Connecting the React frontend

This API is standalone — the React site still talks to Firebase right now. Wiring the frontend to
call this API instead (replacing `src/lib/firebase.js`, `AuthContext`, `useProjects`, etc. with
`fetch`/`axios` calls to these endpoints and storing the JWT) is a separate follow-up — ask whenever
you're ready and I'll do that pass.

## Deploying later

When you're ready to put this online (not just `localhost`), you'll need:
- A hosted PostgreSQL database (Render, Railway, Neon, Azure Database for PostgreSQL, etc.)
- A host for the API itself (Render, Railway, Azure App Service, Fly.io)
- Update `appsettings.json` connection string, `Jwt:Key`, and `Cors:AllowedOrigins` for production
