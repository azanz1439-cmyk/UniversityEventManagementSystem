# University Event Management System (UEMS)

A complete **University Event Management System** built with **ASP.NET Core MVC (.NET 8)**,
**Entity Framework Core**, **SQL Server**, **Bootstrap 5**, **jQuery/AJAX** and **Chart.js**.

It lets a university create, manage and monitor **events, registrations, attendance**
and **feedback**, with two roles: **Admin** and **Student**.

---

## Features

### Admin
- Secure login / logout, role-based access
- Manage events — full CRUD (Create, Edit, Delete, Details)
- Live AJAX event search + category/status filters
- Mark / update attendance per event (AJAX, no page refresh)
- View attendance records and attendance percentage
- View feedback reports (average ratings) and per-event feedback
- Dashboard with summary cards and **Chart.js** charts (monthly events, registrations)

### Student
- Self-registration + login / logout
- Browse, search and filter events
- Register / cancel registration (with **capacity** and **duplicate** checks, AJAX)
- View "My Registrations"
- Submit feedback with a 1–5 **star rating** and comments

---

## Tech Stack
- ASP.NET Core MVC (.NET 8), C#
- Entity Framework Core 8 (Code First + Migrations)
- SQL Server / LocalDB
- Bootstrap 5, Bootstrap Icons, HTML5, CSS3
- JavaScript, jQuery, AJAX
- Chart.js
- Cookie Authentication + Role Authorization
- Repository pattern + Dependency Injection

---

## Project Structure
```
UniversityEventManagement/
├── Controllers/      # Account, Events, Registrations, Attendance, Feedback, Dashboard, Home
├── Models/           # User, Event, Registration, Attendance, Feedback (+ ViewModels)
├── Data/             # ApplicationDbContext, DbSeeder
├── Repository/       # IGenericRepository + entity repositories
├── Helpers/          # ClaimsPrincipal extensions
├── Views/            # Razor views (Bootstrap 5 UI) + shared _Layout (navbar/sidebar)
├── Migrations/       # EF Core migrations
├── Database/         # Reference SQL script
├── Docs/             # Planning, report, testing docs
├── wwwroot/          # css/site.css, js/site.js
├── appsettings.json  # Connection string
└── Program.cs        # App startup, DI, auth, EF, seeding
```

---

## Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (Express/Developer) **or** SQL Server LocalDB (ships with Visual Studio)
- (Optional) `dotnet-ef` tool: `dotnet tool install --global dotnet-ef --version 8.0.*`

---

## Installation

```bash
# 1. Clone / open the project
cd UniversityEventManagement

# 2. Restore NuGet packages
dotnet restore

# 3. Build
dotnet build
```

### Required NuGet Packages (already referenced in the .csproj)
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.10
dotnet add package Microsoft.EntityFrameworkCore.Tools      --version 8.0.10
dotnet add package Microsoft.EntityFrameworkCore.Design     --version 8.0.10
```

---

## Database Setup

The app uses **EF Core Code First** and will **create the database and tables
automatically** on first run (it applies migrations and seeds demo data).

1. Set your connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=UniversityEventManagementDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```
   For a full SQL Server instance use, e.g.:
   ```
   Server=localhost;Database=UniversityEventManagementDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True
   ```

2. (Optional) Apply migrations manually instead of at startup:
   ```bash
   dotnet ef database update
   ```

3. (Optional) Create the schema manually with the provided script:
   `Database/UniversityEventManagementDB.sql`

---

## Running the Project
```bash
dotnet run
```
Then open the URL printed in the console (e.g. `https://localhost:5001`).

---

## Login Credentials (seeded automatically)
| Role | Email | Password |
|------|-------|----------|
| Admin | `admin@university.edu` | `Admin@123` |
| Student | `ali@university.edu` | `Student@123` |
| Student | `sara@university.edu` | `Student@123` |

> New students can also self-register from the **Register** page.

---

## Notes
- Passwords are stored **hashed** (ASP.NET Core `PasswordHasher`, PBKDF2).
- All state-changing requests are protected with **anti-forgery tokens**.
- See `Docs/` for the planning document, full project report and test cases.
