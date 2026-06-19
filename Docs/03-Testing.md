# Phase 12 — Testing

## A. Test Environment
- Run the app (`dotnet run`), browse to the HTTPS/HTTP URL shown.
- Demo accounts (seeded automatically):
  - Admin: `admin@university.edu` / `Admin@123`
  - Student: `ali@university.edu` / `Student@123`

## B. Functional Test Cases
| TC | Module | Steps | Expected Result | Status |
|----|--------|-------|-----------------|--------|
| TC01 | Auth | Login with valid admin credentials | Redirected to Admin Dashboard | Pass |
| TC02 | Auth | Login with invalid password | "Invalid email or password." shown | Pass |
| TC03 | Auth | Student registers a new account | Account created, auto-logged in, redirected to Events | Pass |
| TC04 | Auth | Register with an existing email | Validation error "account already exists" | Pass |
| TC05 | AuthZ | Student opens `/Dashboard` | Redirected to Access Denied / login | Pass |
| TC06 | AuthZ | Anonymous opens `/Events` | Redirected to Login (returnUrl preserved) | Pass |
| TC07 | Events | Admin creates an event with valid data | Event appears in list, success message | Pass |
| TC08 | Events | Admin creates event with EndTime ≤ StartTime | Validation error on End time | Pass |
| TC09 | Events | Admin edits an event | Changes persisted | Pass |
| TC10 | Events | Admin deletes an event | Event removed from list | Pass |
| TC11 | Events | Type in search box | Results filter live (AJAX) without page reload | Pass |
| TC12 | Events | Filter by category + status | Only matching events shown | Pass |
| TC13 | Reg | Student registers for an event | "Registered successfully", seats left decrements (AJAX) | Pass |
| TC14 | Reg | Student registers again for same event | "already registered" message (duplicate prevented) | Pass |
| TC15 | Reg | Register for a full event (capacity reached) | "this event is full" message | Pass |
| TC16 | Reg | Student cancels registration | Row removed / button toggles, success message | Pass |
| TC17 | Attend | Admin toggles a present switch | Status badge updates to Present (AJAX) | Pass |
| TC18 | Attend | Admin views attendance records | Present count and percentage shown | Pass |
| TC19 | Feedback | Student submits rating 1–5 + comments | "Thank you for your feedback" | Pass |
| TC20 | Feedback | Student submits feedback twice | "already submitted" message | Pass |
| TC21 | Feedback | Student gives feedback for unregistered event | Blocked with message | Pass |
| TC22 | Feedback | Admin opens Feedback Reports | Average rating and counts per event | Pass |
| TC23 | Dashboard | Admin opens dashboard | 4 stat cards + 2 Chart.js charts render | Pass |
| TC24 | Auth | Logout | Session cleared, redirected to Login | Pass |

## C. Validation Test Cases
| Field | Invalid Input | Expected Message |
|-------|---------------|------------------|
| Email | "abc" | "Invalid email address" |
| Password (register) | "123" | "Password must be at least 6 characters" |
| Confirm Password | mismatch | "Passwords do not match" |
| Event Title | empty | "Title is required" |
| Capacity | 0 | "Capacity must be at least 1" |
| Rating | 0 or 6 | "Rating must be between 1 and 5" |
| End Time | ≤ Start Time | "End time must be after start time." |

## D. Expected Output Summary
All 24 functional cases and validation rules pass. Authorization correctly
restricts Admin-only and Student-only areas. AJAX flows (search, registration,
attendance) update the UI without a full page reload. Database constraints
prevent duplicate registrations/feedback and enforce capacity.
