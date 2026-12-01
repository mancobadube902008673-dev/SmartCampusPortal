# Practical 11 - Smart Campus Service Portal (Feature Extension)

**Student:** Mancoba Mdumiseni Dube | Enrollment 92400103480 | Div 5EC6, Batch B | Marwadi University

This project **extends the Student Management REST API from Practical 10** into a Smart Campus Service Portal.
Students raise service requests (maintenance, IT support, library, hostel, transport), staff resolve them,
and everyone is kept informed through announcements and notifications. Stack: ASP.NET Core 8 Web API,
Entity Framework Core (SQLite), JWT authentication, Swagger UI.

## New features added on top of Practical 10
| # | Feature | Details |
|---|---|---|
| 1 | Authentication and roles | Register/login with JWT. Roles: **Admin**, **Staff**, **Student**. PBKDF2 password hashing. |
| 2 | Service requests | Create, edit, delete, search, filter by status/category/priority, paging. Students see only their own. |
| 3 | Status workflow | Open -> InProgress -> Resolved -> Closed (or Rejected). Invalid jumps return 400. |
| 4 | Assignment | Admin assigns a request to a staff member. |
| 5 | Comments | Requester and staff discuss a request. |
| 6 | Ratings | Requester rates the service (1-5) once the request is Resolved/Closed. |
| 7 | Announcements | Staff/Admin publish; targeted at All, Students or Staff; optional expiry. |
| 8 | Notifications | Automatic on new request, assignment, status change and comments; unread count; mark read. |
| 9 | Dashboard | Totals by status/category, urgent active requests, average rating, average resolution time. |
| 10 | Protected Student module | Practical 10 CRUD kept; read = Staff/Admin, write = Admin. |

## Run in Visual Studio 2022
Requirements: Visual Studio 2022 (17.8+) with the **ASP.NET and web development** workload and the .NET 8 SDK.
Internet is needed once for NuGet restore.

1. Unzip, then double-click `SmartCampusPortal.sln`.
2. Choose the **https** profile and press **F5**.
3. Swagger UI opens at `https://localhost:7166/swagger`.
4. Call `POST /api/auth/login`, copy the `token` from the response, click **Authorize** (top right) and paste it.

Command line alternative:
```
cd SmartCampusPortal
dotnet run --launch-profile https
```
The SQLite file `smartcampus.db` is created on first run with demo data. Delete it to reset.

## Demo accounts (development only)
| Role | Email | Password |
|---|---|---|
| Admin | admin@campus.local | Admin@123 |
| Staff | staff@campus.local | Staff@123 |
| Student | student@campus.local | Student@123 |

## Endpoints
| Method | URL | Who | Purpose |
|---|---|---|---|
| POST | /api/auth/register | anyone | Create a Student account |
| POST | /api/auth/login | anyone | Get JWT |
| GET | /api/auth/me | signed in | Profile |
| GET | /api/requests | signed in | List (students: own only) |
| GET | /api/requests/{id} | owner/staff/admin | Details + comments |
| POST | /api/requests | signed in | Raise request |
| PUT | /api/requests/{id} | owner/admin, while Open | Edit |
| DELETE | /api/requests/{id} | admin, or owner while Open | Delete |
| PATCH | /api/requests/{id}/status | staff/admin (student: Resolved->Closed) | Change status |
| PATCH | /api/requests/{id}/assign | admin | Assign to staff |
| POST | /api/requests/{id}/comments | owner/staff/admin | Comment |
| POST | /api/requests/{id}/rating | owner | Rate service |
| GET | /api/announcements | signed in | Active announcements for my role |
| POST | /api/announcements | staff/admin | Publish |
| DELETE | /api/announcements/{id} | admin | Remove |
| GET | /api/notifications, /unread-count | signed in | My notifications |
| POST | /api/notifications/{id}/read, /read-all | signed in | Mark read |
| GET | /api/dashboard/summary | signed in | Statistics (role aware) |
| GET | /api/users?role=Staff | admin | List users |
| GET/POST/PUT/DELETE | /api/students | staff/admin read, admin write | Practical 10 module |

Ready-made requests (with automatic token handling) are in `SmartCampusPortal.http`.

## Suggested demo flow
1. Login as **student** -> POST a request -> note its id.
2. Login as **admin** -> GET `/api/users?role=Staff` -> PATCH `/assign`.
3. Login as **staff** -> PATCH `/status` to `Resolved` with a note.
4. As **student**: GET `/api/notifications`, POST `/rating`, PATCH `/status` to `Closed`.
5. As **admin**: GET `/api/dashboard/summary`.

## Project structure
`Models/` entities and enums | `Dtos/` request/response objects with validation | `Data/` DbContext + seeder |
`Services/` business rules | `Controllers/` thin HTTP layer | `Security/` password hashing and current-user helper |
`Middleware/` + `Exceptions/` error handling (400/401/403/404/409/500 as ProblemDetails) | `Program.cs` wiring.

## Security note
The JWT secret in `appsettings.json` and the demo passwords are for coursework only. In a real deployment, keep
the key in user-secrets or environment variables and remove the demo accounts.
