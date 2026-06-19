# Phase 1 — Project Planning

## 1. Project Overview
The **University Event Management System (UEMS)** is an ASP.NET Core MVC (.NET 8)
web application that lets a university **create, manage and monitor events,
student registrations and attendance**, and collect feedback. It has two actors:

- **Admin** — manages events, attendance and views reports/dashboards.
- **Student** — browses events, registers/cancels, views attendance and gives feedback.

The system replaces manual, paper-based event handling with a centralized,
role-secured, data-driven platform.

## 2. Functional Requirements
| # | Requirement |
|---|-------------|
| FR1 | Users can log in; students can self-register for an account. |
| FR2 | Role-based access control (Admin vs Student). |
| FR3 | Admin can Create, Read, Update, Delete events (CRUD). |
| FR4 | Events can be searched and filtered (by text, category, status) live via AJAX. |
| FR5 | Students can register for and cancel registration of events. |
| FR6 | System prevents duplicate registrations and enforces event capacity. |
| FR7 | Admin can mark/update attendance per event (AJAX, no page refresh). |
| FR8 | Students can submit a rating (1–5) and comments as feedback. |
| FR9 | Admin can view feedback reports (averages) and per-event feedback. |
| FR10 | Admin dashboard shows totals and Chart.js charts. |

## 3. Non-Functional Requirements
- **Security** — hashed passwords (PBKDF2 via `PasswordHasher`), cookie auth,
  anti-forgery tokens, role authorization, parameterized queries via EF Core.
- **Usability** — responsive Bootstrap 5 UI (navbar, sidebar, cards, tables).
- **Performance** — async EF Core data access; debounced AJAX search.
- **Maintainability** — layered architecture with the Repository pattern + DI.
- **Portability** — runs on any OS with .NET 8; SQL Server / LocalDB backend.
- **Reliability** — DB constraints (unique indexes, FK, check) protect data integrity.

## 4. Use Case Diagram (description)
```
            +-----------------------------+
            |   University Event System    |
            +-----------------------------+
   Admin ---> Login / Logout
   Admin ---> Manage Events (Create/Edit/Delete/View/Search)
   Admin ---> Mark / Update / View Attendance
   Admin ---> View Dashboard & Reports
   Admin ---> View Feedback Reports

 Student ---> Register account / Login / Logout
 Student ---> Browse & Search Events
 Student ---> Register / Cancel Registration
 Student ---> View My Registrations
 Student ---> View Attendance
 Student ---> Submit Feedback (Rating + Comments)
```
- **Admin** is the primary actor for management use cases.
- **Student** is the primary actor for participation use cases.
- Shared use cases: Login, Logout, View Event Details.

## 5. ER Diagram (description)
Entities and key relationships:
- **User** (1) ──< **Event** : a user (Admin) *creates* many events (`CreatedBy`).
- **User** (1) ──< **Registration** >── (1) **Event** : many-to-many between
  Students and Events, realized by the `Registration` join entity.
- **User** (1) ──< **Attendance** >── (1) **Event** : attendance record per student/event.
- **User** (1) ──< **Feedback** >── (1) **Event** : one feedback per student/event.

```
Users 1 ──────< Events           (CreatedBy)
Users 1 ──────< Registrations >────── 1 Events
Users 1 ──────< Attendances   >────── 1 Events
Users 1 ──────< Feedbacks      >────── 1 Events
```
Unique constraints `(StudentId, EventId)` on Registrations/Attendances/Feedbacks
enforce one-per-student-per-event.

## 6. System Architecture
A classic **layered MVC + Repository** architecture:

```
+-------------------------------------------------------------+
|  Presentation (Views: Razor + Bootstrap 5 + jQuery/AJAX)    |
+-------------------------------------------------------------+
|  Controllers (Account, Events, Registrations, Attendance,   |
|               Feedback, Dashboard, Home)                     |
+-------------------------------------------------------------+
|  Repository layer (IGenericRepository<T> + specific repos)  |
+-------------------------------------------------------------+
|  Data layer (ApplicationDbContext - EF Core)                |
+-------------------------------------------------------------+
|  SQL Server (UniversityEventManagementDB)                   |
+-------------------------------------------------------------+

Cross-cutting: Cookie Authentication + Role Authorization,
Dependency Injection, Anti-forgery, Data Annotations validation.
```
- **Controllers** orchestrate requests, enforce `[Authorize]` rules and return Views/JSON.
- **Repositories** encapsulate all data access behind interfaces (testable, DI-injected).
- **EF Core** maps models to tables and applies migrations automatically at startup.
