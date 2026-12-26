# PADAYON

PADAYON is an ASP.NET Core MVC student and registrar portal. This guide helps a developer or tester run the app locally and create its SQL Server database.

## Requirements

- .NET 10 SDK
- SQL Server Express with a local `SQLEXPRESS` instance, or another SQL Server instance you can connect to
- A terminal opened at the repository root

## 1. Configure SQL Server

The default development connection string in `PADAYON/appsettings.Development.json` is:

```text
Server=localhost\SQLEXPRESS;Database=PADAYON_CourseCatalog;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True
```

Make sure the SQL Server service and `SQLEXPRESS` instance are running. The Windows account running the app needs permission to create the database (when it does not exist) and modify its schema.

If your SQL Server instance differs, override the connection string with .NET User Secrets from the app project directory:

```powershell
cd .\PADAYON
dotnet user-secrets set "ConnectionStrings:PadayonContext" "Server=localhost\SQLEXPRESS;Database=PADAYON_CourseCatalog;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True"
```

Replace the `Server` value with your instance name as needed. For a SQL login rather than Windows authentication, use a connection string with `User Id` and `Password`, and store it as a User Secret rather than committing it to a settings file.

## 2. Create and update the database

From the app project directory (`PADAYON`):

```powershell
dotnet tool restore
dotnet restore
dotnet ef database update
```

The checked-in Entity Framework Core migrations create the `PADAYON_CourseCatalog` database and its tables, including ASP.NET Core Identity tables. The migration also inserts the initial academic term and course catalog. You do not need to create the database manually or generate a new migration for a fresh local setup.

Whenever new migrations are added to the project, apply them to your local database by running `dotnet ef database update` again.

## 3. Configure development test accounts

The development data seeder runs when the app starts in the `Development` environment. It creates the Student, Admin, and Registrar roles, sample announcements, and test accounts when the corresponding passwords are configured. Set passwords from the app project directory before starting the app:

```powershell
dotnet user-secrets set "SeedUsers:Student" "ChangeThisStudentPassword1!"
dotnet user-secrets set "SeedUsers:Admin" "ChangeThisAdminPassword1!"
dotnet user-secrets set "SeedUsers:Registrar" "ChangeThisRegistrarPassword1!"
```

These are example values: replace them with passwords you choose. User Secrets are local to your development environment and are not committed with the source code.

| Role | Sign-in page | Email |
| --- | --- | --- |
| Student | `/Account/Login` | `student@iskolarngbayan.pup.edu.ph` |
| Admin | `/Account/AdminLogin` | `ccis.admin@pup.edu.ph` |
| Registrar | `/Account/AdminLogin` | `registrar@pup.edu.ph` |

Use the password you configured for that role. The seeded accounts and passwords are for local development/testing only; do not use them in production.

## 4. Run and access the app

From the app project directory:

```powershell
dotnet run --launch-profile https
```

Open the app at:

- Student sign-in: <https://localhost:7183/Account/Login>
- Admin/Registrar sign-in: <https://localhost:7183/Account/AdminLogin>
- HTTP alternative: <http://localhost:5177>

The HTTPS profile may require trusting the local ASP.NET Core development certificate:

```powershell
dotnet dev-certs https --trust
```

The app also starts automatically with the student sign-in page if you open the root URL.

## API testing

The repository includes [PADAYON/Portal.http](PADAYON/Portal.http) and [PADAYON/Courses.http](PADAYON/Courses.http) request collections for an editor with the REST Client extension. Start the app, sign in to obtain an Identity cookie, and provide an antiforgery token for state-changing requests; the request files include reminders and examples.

In the Development environment, the OpenAPI document is available at <https://localhost:7183/openapi/v1.json>.

## Troubleshooting

- **If you cannot connect to SQL Server:** Confirm the SQL Server service is running and that the connection string's server/instance name is correct.
- **If the database creation or migration is denied:** Grant the current Windows account permission to create databases and change the target database, or ask your SQL Server administrator to create the database and grant access.
- **If a seeded account cannot sign in:** Confirm its matching `SeedUsers` password secret is configured, then restart the app. The seeder only creates missing accounts; changing a secret does not reset the password of an account that already exists.
- **An HTTPS certificate warning:** Run `dotnet dev-certs https --trust` and restart the browser.

## Other Resources:
Figma Repo: https://www.figma.com/design/nTosk1nIOR1VIgQTn7maMy/DAA?m=auto&t=6tmPNo8c7GFrtKIT-1

