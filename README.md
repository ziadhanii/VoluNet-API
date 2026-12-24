# Taw3ny API

A RESTful backend API for **Taw3ny**, a volunteer and charity management platform. It provides endpoints for managing charities, volunteering opportunities, volunteer applications, attendance (QR check-in/out), volunteer hours, daily tasks, rewards, notifications, statistics, and AI-powered chatbot assistance.

## Technologies Used

- **Framework:** ASP.NET Core Web API (.NET 11.0)
- **Architecture:** Clean / Layered Architecture (`API`, `Core`, `Infrastructure`)
- **Database & ORM:** SQL Server with Entity Framework Core & Soft Delete (`ISoftDeletable` + global query filters)
- **Patterns & Abstractions:**
  - **Result Pattern:** `Result`, `Result<T>`, `Error`, and `ResultExtensions.ToProblem()` (`ProblemDetails`) with centralized static error classes under `Core/Errors/`
  - **Pagination:** `PaginatedList<T>` under `Core/Common/`
  - **Repository & Unit of Work:** Generic repository with specifications and query specifications (`SpecificationsEvaluator`), a transaction pass-through on the unit of work for multi-table deletes, and aggregate helpers (`SumAsync`, `GetCountWithSpecAsync`) so no service needs a `DbContext`
- **Validation:** FluentValidation (`ValidationFilter` + request contracts)
- **Object Mapping:** Mapster (`Mapster` + `Mapster.DependencyInjection`) with unified `PictureUrlHelper`
- **Authentication & Authorization:** ASP.NET Core Identity & JWT Bearer Authentication
- **Real-Time & Caching:** SignalR (`NotificationHub`) & In-Memory Caching (`IMemoryCache`)
- **API Documentation:** Swagger / OpenAPI (`Swashbuckle.AspNetCore`) & Scalar (`Scalar.AspNetCore`)
- **AI Integrations:** Google Gemini (`DotnetGeminiSDK`, `MSCC.GenerativeAI`)
- **Utilities:** MailKit / MimeKit, QRCoder, ClosedXML, iTextSharp

## Project Structure

- `API/` — Web API entry point: controllers, FluentValidation validators and the validation filter, the multipart form models that bind file uploads (`Contracts/Forms/`), the exception handler (`Errors/`), hubs, caching attributes, `ResultExtensions`, the Mapster configuration (`Mapping/`), and one registration extension file per concern (`Extensions/`: logging, persistence, identity, application services, mapping, validation, controllers, real time, OpenAPI, pipeline). `Program.cs` is the sequence of those calls. A controller action only takes the request, calls one service method and turns its `Result` into a response.
- `Core/` — Domain and contracts, with no EF Core or ASP.NET dependency: the entities that map the tables (`Entities/`), every request and response contract (`Contracts/Requests/` and `Contracts/Responses/`, one folder per feature), service and repository interfaces (`Interfaces/`), domain events (`Events/`), enums, shared primitives (`Common/`: `Result`, `Error`, `PaginatedList`, `PagedResponse`), static error classes (`Errors/`), settings, constants, and the business rules that need no I/O (`Services/`)
- `Infrastructure/` — EF Core `Taw3nyContext`, entity configurations (`Data/Configurations/`), migrations, data seeding, generic repository with unit of work and specification evaluator (`Repositories/`), the entity configurations, the query-filter and save conventions, the service implementations that touch the database or an outside system (`Services/`), the domain event handlers (`Handlers/`), and the email templates read at runtime (`Templates/Emails/`)
- `Taw3ny.slnx` — .NET solution file (the XML solution format)

## Getting Started

1. **Prerequisites:**
   - [.NET 11.0 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
   - SQL Server (configured in `API/appsettings.json` or user secrets)

2. **Restore and build:**
   ```bash
   dotnet restore
   dotnet build
   ```

3. **Apply Database Migrations:**
   ```bash
   dotnet ef database update --project Infrastructure --startup-project API
   ```

4. **Run the API:**
   ```bash
   dotnet run --project API
   ```

5. **API Documentation:**
   - **Swagger UI:** `/` (root URL)
   - **Scalar API Reference:** `/scalar/v1`

## Roles and their lifecycles

Three roles exist: `Volunteer`, `Charity` and `Admin`. Every controller action is gated by one of them, and the states below are the states the code actually enforces. Where a state is recorded but not enforced, that is said so.

Routes have no `/api` prefix: a controller named `CertificatesController` is served at `/Certificates`, and every path below is relative to that.

### Volunteer

| State | What moves it there | Who triggers it | Endpoint |
| --- | --- | --- | --- |
| Registered | Name, email, phone, password, governorate and accepted terms | Volunteer | `POST /Auth/register-volunteer` |
| Email confirmed | The six-digit code mailed at registration is entered | Volunteer | `POST /Auth/verify-email`, `POST /Auth/resend-verification-code` |
| Signed in | Password checked, JWT access token and refresh token issued | Volunteer | `POST /Auth/login` |
| Profile complete | Any profile field filled in; every field is optional | Volunteer | `PUT /Profile/volunteer` |
| Identity verified | A charity checks the 14-digit national ID; birth date, gender and governorate are written from it | Charity | `POST /Charities/volunteers/{volunteerId}/identity-verification` |
| Applied | Application created against an open opportunity with space | Volunteer | `POST /Applications/{opportunityId}` |
| Approved or rejected | Charity decides, and the volunteer is notified | Charity | `POST /Applications/{id}/approval`, `POST /Applications/{id}/rejection` |
| Attended | The charity's QR is scanned; the first scan checks in, the next checks out | Volunteer | `POST /Attendance/scans`, `POST /Attendance/event-scans` |
| Hours confirmed | Charity confirms the attendance with an hour count | Charity | `POST /Attendance/{attendanceId}/confirm` |
| Certificate issued | The confirmed hours are snapshotted into a certificate with a code | Volunteer | `POST /Certificates` |

Rules that hold across those transitions:

- An account can be signed in without a confirmed email. Confirmation is recorded and enforced nowhere, so nothing blocks a volunteer who never opens the mail.
- Only an approved application lets a volunteer record attendance for a specific opportunity. `POST /Attendance/event-scans` refuses otherwise.
- Confirming attendance requires the volunteer's identity to be verified, so the ID is demanded at the moment it matters rather than at registration.
- Hours are the charity's number when it supplies one; otherwise they are the whole hours between the two scans, rounded down. An attendance with no departure scan is worth zero.
- An application can be withdrawn by the volunteer at any point before the charity decides: `DELETE /Applications/{id}`.

Around the main path, the volunteer also has: saved opportunities (`POST` and `DELETE /Opportunities/{id}/saves`, listed with `GET /Opportunities?savedByMe=true`), reporting (`POST /Opportunities/{id}/reports`), permanent charity membership (`POST` and `DELETE /Charities/{id}/membership`), points and rewards (`GET /Rewards/points`, `GET /Rewards`, `GET /Rewards?mine=true`, `POST /Rewards/redeem/{rewardId}`), daily tasks (`GET /DailyTasks`, `PUT /DailyTasks/{id}/completion`, `DELETE /DailyTasks/{id}/completion`), their own hours (`GET /Attendance/record`, `GET /VolunteerHours/my-hours`), notifications and their per-category preferences, and `GET /Dashboard/volunteer`.

### Charity

| State | What moves it there | Who triggers it | Endpoint |
| --- | --- | --- | --- |
| Registered | Charity name, email, phone, address, registration number and accepted terms; `VerificationStatus` starts as `Unsubmitted` | Charity | `POST /Auth/register-charity` |
| Verification submitted | A registration document is uploaded; status becomes `Pending` | Charity | `POST /Charities/verification` |
| Verified | Admin approves the document; status becomes `Approved` | Admin | `POST /Admin/charities/{charityId}/verification/approve` |
| Rejected | Admin rejects it with a reason; status becomes `Rejected` | Admin | `POST /Admin/charities/{charityId}/verification/reject` |
| Publishing | Opportunity created and visible to volunteers | Charity | `POST /Opportunities` |
| Suspended | Account soft-deleted, so it drops out of every query | Admin | `POST /Admin/charities/{charityId}/suspend` |
| Restored | Account returned to service | Admin | `POST /Admin/charities/{charityId}/restore` |

Rules:

- Only an `Approved` charity can create an opportunity. The service refuses with `Charity.NotVerified` and the validator never gets that far.
- A charity only ever sees its own opportunities through `GET /Opportunities`, and can only update or delete its own.
- Confirming or rejecting an application, confirming attendance and verifying a volunteer's identity all check that the record belongs to the calling charity. Before that check existed, any charity could act on any application by id.
- A charity may verify the identity of a volunteer who is a member of it, or who has an approved application for one of its opportunities.
- Suspension is a soft delete: the account stays in the database, its token stays technically valid until it expires, and every query stops returning it.

Operating endpoints: its own QR for check-in (`GET /Attendance/qr-code`, `GET /Attendance/qr-code/file` for a PDF), a per-event QR (`GET /Attendance/events/{opportunityId}/qr-code`), pending attendance for an event (`GET /Attendance/pending/{opportunityId}`), confirming or rejecting attendance with optional proof photos (`POST /Attendance/{attendanceId}/confirm`, `.../reject`, `.../proofs`), an attendance CSV (`GET /Attendance/reports?opportunityId=`), a volunteer's record before deciding (`GET /Applications/{id}/volunteer-record`), its own dashboards (`GET /Dashboard/charity`), and its member list (`GET /CharityVolunteers/charities`).

### Admin

| State | What moves it there | Who triggers it | Endpoint |
| --- | --- | --- | --- |
| Exists | Created by the seeder or directly in the database; there is no self-registration for admin | Operator | `DatabaseSeeder` |
| Reviewing verifications | Reads the queue and a charity's document | Admin | `GET /Admin/charities`, `GET /Admin/charities/{charityId}` |
| Deciding | Approves or rejects a charity verification | Admin | `POST /Admin/charities/{charityId}/verification/approve`, `.../reject` |
| Moderating accounts | Suspends or restores a charity or a volunteer | Admin | `POST /Admin/{charities|volunteers}/{id}/suspend`, `.../restore` |
| Moderating content | Removes an opportunity with a reason, or restores one | Admin | `DELETE /Admin/opportunities/{opportunityId}`, `POST /Admin/opportunities/{opportunityId}/restore` |
| Handling reports | Works the queue of opportunities volunteers reported | Admin | `GET /Admin/reports`, `PUT /Admin/reports/{id}` |
| Reading the record | Audit trail, statistics, lookup values | Admin | `GET /Admin/audit`, `GET /Admin/statistics`, `GET /Admin/lookups` |

The admin is also the only role that creates daily tasks (`POST /DailyTasks`) and rewards (`POST /Rewards`), because both are platform-wide rather than owned by one charity.

## Shared conventions

### Authentication and authorization

- `POST /Auth/login` returns an access token and sets the refresh token as an HTTP-only cookie. `POST /Auth/refresh-token` and `POST /Auth/revoke-token` manage the pair.
- Passwords: `POST /Auth/change-password` while signed in; `POST /Auth/request-password-reset` then `POST /Auth/confirm-reset-password` with the mailed code when locked out.
- Access tokens carry the user id, the email and the role. `GET /Auth/current-user` returns the caller as the API sees them.
- A missing or expired token is `401`. A valid token without the role an endpoint requires is `403`.

### Error shape

Every failure is `application/problem+json`, whether it came from a service or from validation:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Bad Request",
  "status": 400,
  "errors": ["Attendance.InvalidHours", "The hours must be greater than zero and no more than 24."]
}
```

`errors[0]` is a stable code from the static error classes in `Core/Errors/`, and `errors[1]` is the message to show a person. Unhandled exceptions are caught by `IExceptionHandler`, logged with a trace id, and returned as a 500 with the same shape; the stack trace appears only in development.

### Validation

Requests are validated by FluentValidation before the action runs, through a global filter. A failure returns a 400 with the messages grouped by field. Services still check the rules that need the database, such as "this opportunity is full".

### Paging

List endpoints that take a `PagedRequest` accept `page` (default 1) and `pageSize` (default 8, capped at 50; anything outside 1 to 50 is clamped to 50). The response is:

```json
{
  "items": [],
  "pageNumber": 1,
  "totalPages": 3,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

### Sorting

`GET /Opportunities` takes `?sort=field` or `?sort=field:desc` against a whitelist: `startDate`, `endDate`, `title`, `category`, `location`, `maxVolunteers`, `createdAt`. An unknown field is a 400 that names the allowed ones instead of quietly returning the default order.

### Caching

The three dashboard endpoints are cached in memory for 60 seconds each through a `[Cache]` attribute; everything else reads live. Cached responses are the aggregate numbers on those dashboards, never a record a user is about to act on.

### Images

Images are uploaded as multipart form data, stored through `IImageService`, and returned as a URL in the response. Every path stored in the database is the full path the file was saved to, so a response can hand the client a usable link without a second lookup.

### Domain events

An entity collects domain events when something meaningful happens to it: an account is created, an application is submitted or decided, attendance is checked in, a task is completed, a reward is redeemed, a charity verification is decided, an account is suspended or restored. The DbContext collects those events during the save, clears them, and publishes them through `IDomainEventDispatcher` only after the save has succeeded, so nothing is announced that did not commit. Each event has one handler in `Infrastructure/Handlers/`, and the handler is what talks to the notification dispatcher. No service calls the notification dispatcher directly.

### Notifications

Notifications are written in-app and pushed over SignalR at `/hubs/notification`, which requires a token. They are raised by the domain event handlers, not by the services. A notification that the admin sends to one volunteer by hand is not a domain event; it is delivered through a channel, one class per notify type (`Notification` in-app, `Email`), picked by `INotificationChannelSelector`. Each notification carries a category: `General`, `Applications`, `Attendance`, `Rewards` or `Account`. The dispatcher checks the receiver's preference for that category before writing anything, so a volunteer who turns a category off gets nothing from it. Preferences are read with `GET /Profile/notification-preferences` and changed with `PUT /Profile/notification-preferences`; in-app defaults to on and email to off.

### Certificates and the verification code

`POST /Certificates` snapshots the volunteer's confirmed hours into a certificate with a ten-character code, and `GET /Certificates` lists the ones a volunteer holds. The certificate is a snapshot: when the confirmed hours change, the next request issues a new code, so a printed PDF always verifies as the number it printed.

Verification is public and needs no account:

- `GET /Certificates/{code}` returns only the code, the volunteer's name, the hour count, the issue date and whether the certificate is still valid. No id, email, phone, address or history.
- `GET /Certificates/{code}/file` returns the PDF, which carries the code and a QR code pointing at the verification URL.

### Health and documentation

`GET /health` reports liveness. The OpenAPI document is generated by Swashbuckle and split into `charity`, `volunteer` and `admin` documents under `/swagger/{document}/swagger.json`; the UI over them is Scalar at `/scalar`. There is no Swagger UI.

## Seed data

`Infrastructure/Data/Seed/DatabaseSeeder.cs` fills an empty database so the app is usable on first run: the three roles, an admin, two charities (one approved, one pending), two volunteers (one identity-verified with confirmed hours, one not), opportunities in education, environment and health across Gharbia, Alexandria and Menoufia, applications in approved, pending and rejected states, one confirmed attendance with a proof photo and one pending, a daily task with a completion, a reward with a redeemed instance, a certificate, a report, a saved opportunity, a notification preference and two notifications.

It runs only when `SeedData` is true, which defaults to the environment being `Development`, so production stays empty. It is idempotent: roles are created when missing and the rest is skipped as soon as any user exists. The seeded accounts all use the password `Taw3ny#Dev1`, which is development data and must never be used anywhere real.

## Known issues

- **The old Google Gemini key is still in the repository history.** The chatbot now reads its key from `Chatbot:GeminiApiKey` (configuration, user secrets or the environment) instead of the source, but the key that used to be committed was in a public repository and must be revoked in Google AI Studio. A missing key makes the chatbot answer 500 instead of calling Gemini with an empty key.
- **None open for data access.** Every service now reads and writes through `IUnitOfWork`, specifications and query specifications; no service holds a `DbContext`.
