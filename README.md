# Taw3ny API

A RESTful backend API for **Taw3ny**, a volunteer and charity management platform. It provides endpoints for managing charities, volunteering opportunities, volunteer applications, attendance (QR check-in/out), volunteer hours, daily tasks, rewards, notifications, statistics, and AI-powered chatbot assistance.

## Technologies Used

- **Framework:** ASP.NET Core Web API (.NET 11.0)
- **Architecture:** Clean / Layered Architecture (`API`, `Core`, `Infrastructure`)
- **Database & ORM:** SQL Server with Entity Framework Core & Soft Delete (`ISoftDeletable` + global query filters)
- **Patterns & Abstractions:**
  - **Result Pattern:** `Result`, `Result<T>`, `Error`, and `ResultExtensions.ToProblem()` (`ProblemDetails`) with centralized static error classes under `Core/Errors/`
  - **Pagination:** `PaginatedList<T>` under `Core/Common/`
  - **Repository & Unit of Work:** Generic repository with Specifications (`SpecificationsEvaluator`)
- **Validation:** FluentValidation (`ValidationFilter` + `record` DTOs)
- **Object Mapping:** Mapster (`Mapster` + `Mapster.DependencyInjection`) with unified `PictureUrlHelper`
- **Authentication & Authorization:** ASP.NET Core Identity & JWT Bearer Authentication
- **Real-Time & Caching:** SignalR (`NotificationHub`) & In-Memory Caching (`IMemoryCache`)
- **API Documentation:** Swagger / OpenAPI (`Swashbuckle.AspNetCore`) & Scalar (`Scalar.AspNetCore`)
- **AI Integrations:** Google Gemini (`DotnetGeminiSDK`, `MSCC.GenerativeAI`)
- **Utilities:** MailKit / MimeKit, QRCoder, ClosedXML, iTextSharp

## Project Structure

- `API/` — Web API entry point: controllers, FluentValidation validators and the validation filter, middleware, hubs, caching attributes, `ResultExtensions`, Mapster configuration (`Mapping/`), and the Scalar/Swagger setup. Controllers only bind the request, call a service and map its `Result` to a response.
- `Core/` — Domain and contracts: entities (`BaseEntity`, `ISoftDeletable`, `Volunteer`, `Charity`, `Opportunity`, `DailyTask`, `Reward`, `Attendance`, `Notification`), enums (`Enums/`), shared primitives (`Common/`: `Result`, `Error`, `PaginatedList`), service and repository contracts (`Interfaces/`), specifications, every request/response contract (`DTOs/`, one folder per feature), static error classes (`Errors/`), settings (`Settings/`) and constants
- `Infrastructure/` — EF Core `Taw3nyContext`, entity configurations (`Data/Configurations/`), migrations, data seeding, generic repository with unit of work and specification evaluator (`Repositories/`), and the service implementations (`Services/`)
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

## Known issues

- **Hardcoded Google Gemini API key.** The chatbot calls Gemini with a key written into the source in `Infrastructure/Services/ChatbotService.cs` and in `API/Program.cs` (`AddGeminiClient`). The repository is public, so the key should be revoked and replaced, and both places should read it from configuration (`Chatbot:GeminiApiKey`) instead.
