# University Event Management System — Project Report

---

## 1. Cover Page
**Project Title:** University Event Management System (UEMS)
**Course:** Web Application Development
**Technology:** ASP.NET Core MVC (.NET 8), Entity Framework Core, SQL Server, Bootstrap 5, jQuery/AJAX, Chart.js
**Submitted by:** ____________________
**Roll No / Reg No:** ____________________
**Submitted to:** ____________________
**Department / University:** ____________________
**Date:** ____________________

---

## 2. Abstract
The University Event Management System is a role-based web application that
digitizes the complete lifecycle of university events — creation, publication,
student registration, attendance tracking and post-event feedback. Built on
ASP.NET Core MVC with Entity Framework Core and SQL Server, the system provides
an Admin portal for managing events and monitoring participation through an
analytical dashboard, and a Student portal for discovering and registering for
events. The application demonstrates layered architecture, the repository
pattern, secure authentication/authorization, server- and client-side
validation, and asynchronous AJAX interactions.

## 3. Introduction
Universities run many events (technical, cultural, sports, seminars). Managing
these manually leads to scheduling errors, over-capacity registrations,
unreliable attendance records and lost feedback. UEMS centralizes these tasks
into a single secure web platform with clear separation between administrative
and student responsibilities.

## 4. Objectives
- Provide secure, role-based access for Admins and Students.
- Enable full CRUD management of events with search and filtering.
- Allow students to register/cancel with capacity and duplicate checks.
- Let admins record and review attendance efficiently (AJAX).
- Collect and report student feedback and ratings.
- Present key metrics on an interactive dashboard.

## 5. Tools and Technologies
| Layer | Technology |
|-------|------------|
| Framework | ASP.NET Core MVC (.NET 8) |
| Language | C# 12 |
| ORM | Entity Framework Core 8 (Code First) |
| Database | Microsoft SQL Server / LocalDB |
| UI | HTML5, CSS3, Bootstrap 5, Bootstrap Icons |
| Client scripting | JavaScript, jQuery, AJAX |
| Charts | Chart.js |
| Auth | Cookie Authentication + Role-based Authorization |
| IDE | Visual Studio 2022 / VS Code |

## 6. System Design
**Architecture:** Layered MVC + Repository pattern with Dependency Injection.
- **Presentation:** Razor Views with a shared `_Layout` (navbar + sidebar),
  Bootstrap 5 components, and jQuery/AJAX for live interactions.
- **Controllers:** `Account`, `Events`, `Registrations`, `Attendance`,
  `Feedback`, `Dashboard`, `Home`. Each method is guarded with `[Authorize]`
  / `[Authorize(Roles=...)]` as appropriate.
- **Repository layer:** `IGenericRepository<T>` plus entity-specific
  repositories (`EventRepository`, `RegistrationRepository`, etc.) registered in
  the DI container.
- **Data layer:** `ApplicationDbContext` configures keys, relationships, unique
  indexes and delete behaviors via the Fluent API.

(See `Docs/01-Project-Planning.md` for use-case, ER and architecture diagrams.)

## 7. Database Design
Database **UniversityEventManagementDB** with five tables:

| Table | Primary Key | Important Foreign Keys / Constraints |
|-------|-------------|--------------------------------------|
| Users | UserId | Unique Email |
| Events | EventId | CreatedBy → Users(UserId) |
| Registrations | RegistrationId | StudentId → Users, EventId → Events; Unique (StudentId, EventId) |
| Attendances | AttendanceId | StudentId → Users, EventId → Events; Unique (StudentId, EventId) |
| Feedbacks | FeedbackId | StudentId → Users, EventId → Events; CHECK Rating 1–5; Unique (StudentId, EventId) |

The full DDL is in `Database/UniversityEventManagementDB.sql`. EF Core
migrations in `Migrations/` reproduce the same schema automatically.

## 8. Screenshots Section
> Replace the placeholders below with screenshots captured from your running app.

1. Login page — `[screenshot]`
2. Admin Dashboard (cards + charts) — `[screenshot]`
3. Events list with live search — `[screenshot]`
4. Create / Edit event form — `[screenshot]`
5. Event details + Register (Student) — `[screenshot]`
6. My Registrations — `[screenshot]`
7. Mark Attendance (AJAX switches) — `[screenshot]`
8. Feedback form (star rating) — `[screenshot]`
9. Feedback Reports — `[screenshot]`

## 9. Conclusion
UEMS successfully delivers an end-to-end, secure and responsive solution for
managing university events. It demonstrates core web-development competencies:
MVC architecture, EF Core data modeling, authentication/authorization, validation,
AJAX, and data visualization. The repository pattern and clean layering make the
codebase maintainable and extensible.

## 10. Future Enhancements
- Email / SMS notifications and calendar (.ics) invites.
- QR-code based self check-in for attendance.
- Event categories management and image/banner uploads.
- Waitlist when an event is full.
- Export reports to PDF / Excel.
- Public REST API + SPA (React/Angular) front end.
- Multi-role support (e.g., Faculty/Organizer) and department scoping.
