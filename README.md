# Employee Management & Payroll

ASP.NET Core 8 Web API + Angular 20 client for managing employees and calculating monthly payslips.

## Run it

**Prerequisites:** .NET 8 SDK, Node 22, a SQL Server instance.

1. Create `src/Payroll.Api/appsettings.Local.json` from `appsettings.Local.example.json` (git-ignored; holds the connection string, JWT signing key and demo password).
2. Start the API (applies migrations and seeds demo data in Development):
   ```bash
   dotnet run --project src/Payroll.Api --launch-profile http
   ```
3. Start the client (proxies `/api` to the API):
   ```bash
   cd client && npm install && npm start
   ```
4. Open http://localhost:4200. Swagger is at http://localhost:5287/swagger, health at `/health`.

**Demo users** (password = `Seed:DemoPassword` you configured):

| User | Role | Can do |
|------|------|--------|
| `hr` | HR | Everything |
| `sara` | Employee | View only her own payslip (employee #1) |

**Docker:** copy `.env.example` to `.env`, fill it in, then `docker compose up --build` (client on :4200, API on :5287). The database is external (SQL Server is not part of the compose file).

**Tests:** `dotnet test`

## Architecture

Clean Architecture; dependencies point inwards only:

```
Payroll.Api ──► Payroll.Infrastructure ──► Payroll.Application ──► Payroll.Domain
 (HTTP)          (EF Core, JWT, config)     (use cases, ports)       (entities, payroll rules)
```

| Project | Responsibility |
|---------|----------------|
| **Domain** | `Employee` aggregate, `PayrollCalculator`, `ProgressiveTaxSchedule`, deduction rules, `PayrollPeriod`, rounding rule. No framework references. |
| **Application** | Use-case services (`EmployeeService`, `PayslipService`, `AuthService`), DTOs, FluentValidation validators, and the ports it needs (`IEmployeeRepository`, `IUnitOfWork`, `IClock`, `ICurrentUser`, `IPasswordHasher`, `IAccessTokenIssuer`). |
| **Infrastructure** | Adapters for those ports: EF Core `AppDbContext` + repositories + migrations + seeder, JWT issuing, password hashing, system clock, binding the payroll configuration. |
| **Api** | Thin controllers, global `IExceptionHandler` → RFC 7807 Problem Details, JWT authentication/authorization, Swagger, Serilog, health check. |
| **client** | Angular standalone components by feature (`employees`, `payroll`, `auth`), `core` (auth, interceptor, guards, Problem Details helpers), `shared` (validators, field error component). Components only call API services; no business rules in the UI. |

**Design choices**

- **Strategy pattern for deductions** – `IDeductionRule` (`SocialInsuranceRule`, `IncomeTaxRule`, `EmployeeDeductionsRule`). `PayrollCalculator` runs whatever rules are registered, so a new deduction type is a new class plus one DI line (Open/Closed). New tax rules only change configuration.
- **Repository + Unit of Work** – the application layer never sees EF Core; tests use an in-memory fake.
- **Options pattern** – tax brackets and social insurance come from the `Payroll` section of `appsettings.json` and are validated at startup (`ValidateOnStart`), so an invalid configuration fails fast.
- **Services instead of MediatR** – one interface per use-case area keeps things explicit and avoids a library that is now commercially licensed. Easy to split into command/query handlers if the app grows.
- **Exceptions → HTTP in one place** – validation 400, not found 404, conflict 409, business rule 422, forbidden 403, login 401, anything else 500 (logged, no details leaked). No try/catch in controllers.
- **Authorization on the server** – `HrOnly` policy on employee endpoints; payslip ownership is checked in `PayslipService` (resource-based), and a fallback policy requires authentication everywhere else. Angular guards only improve navigation.
- **Soft delete** – payroll data is historical, so deleted employees are flagged and hidden by a global EF query filter; the unique email index ignores deleted rows.
- **Money** – `decimal` everywhere (exact base-10 arithmetic, no floating-point drift), stored as `decimal(18,2)`.

**Libraries and why**

| Library | Reason |
|---------|--------|
| EF Core (SqlServer) | ORM, migrations, LINQ queries |
| FluentValidation | Declarative, unit-testable validation rules outside the controllers |
| Microsoft.IdentityModel.JsonWebTokens / JwtBearer | Issuing and validating JWTs (security code should not be hand-rolled) |
| ASP.NET Core Identity `PasswordHasher` (shared framework) | Salted PBKDF2 password hashing |
| Serilog | Structured JSON logs + request logging |
| Swashbuckle | OpenAPI / Swagger UI |
| xUnit | Unit tests (no mocking library; small hand-written fakes are enough) |

No UI kit was used: the screens are simple and SCSS is enough.

## Payroll rules and assumptions

```
Gross            = base salary + allowances
Social insurance = min(base salary × rate, monthly cap)     (cap optional)
Income tax       = progressive brackets applied to gross
Net              = gross − social insurance − income tax − employee deductions
```

Default configuration: 0% up to 5,000 · 10% from 5,000 to 15,000 · 20% above 15,000; social insurance 11% capped at 1,500.

- **Rounding:** every payslip line is rounded to 2 decimals, midpoint **away from zero** (5.025 → 5.03). Totals are the sums of the rounded lines, so the payslip always adds up exactly.
- Brackets apply to **monthly** gross income (no annualisation). Bracket upper limits are inclusive: income exactly on a boundary is taxed at the lower rate.
- Tax is calculated on gross, not on gross minus social insurance.
- Social insurance is based on base salary only (not allowances); the cap limits the contribution amount.
- Allowances and other deductions are fixed monthly amounts stored per employee.
- **Inactive employees** get no payslip (422). A month that ends before the hire date is rejected (422). An employee hired during the month gets a full month (no proration).
- If deductions would exceed gross, the request is rejected (422) instead of producing a negative net.
- The payslip is calculated on request and not stored. Status/salary changes therefore also apply to past months.
- "Hire date cannot be in the future" uses the server's UTC date.
- Emails are trimmed and lower-cased; uniqueness is case-insensitive.

## Known limitations / next steps

- Payslips are not persisted or versioned. Next step: a `PayrollRun` that stores issued payslips and salary history, so past months never change.
- Departments are free text. A lookup table would avoid typos.
- No refresh tokens. The JWT is kept in `localStorage` (simple, but exposed to XSS). An httpOnly cookie or OIDC (Keycloak/Entra) would be the next step.
- No integration tests against a real database (e.g. Testcontainers + `WebApplicationFactory`) and no Angular component tests.
- Email uniqueness is checked in code and by a unique index. A race between two requests would surface as a 500 instead of a 409.
- No optimistic concurrency (rowversion) on employee updates.

## AI usage

See [`ai-usage/`](ai-usage/README.md).
