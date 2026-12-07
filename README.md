# VoluNet API

A RESTful backend API for **VoluNet**, a volunteer and charity management platform. It provides endpoints for managing charities, volunteering opportunities, volunteer applications, attendance, volunteer hours, daily tasks, community posts, notifications, identity verification, statistics, and AI-powered chatbot/assistant features.

## Technologies Used

- **Framework:** ASP.NET Core Web API (.NET 9.0)
- **Architecture:** Clean / Layered Architecture (`API`, `Core`, `Infrastructure`)
- **Database & ORM:** SQL Server with Entity Framework Core 9
- **Authentication & Authorization:** ASP.NET Core Identity, JWT Bearer Authentication, and OAuth (Google, Facebook, Microsoft, Twitter)
- **Real-Time & Caching:** SignalR, StackExchange.Redis
- **AI Integrations:** Google Gemini (`DotnetGeminiSDK`, `MSCC.GenerativeAI`), Azure OpenAI, OpenAI, DeepSeek (`Ater.DeepSeek.Core`)
- **Utilities:** AutoMapper, Swagger / OpenAPI (`Swashbuckle.AspNetCore`), MailKit / MimeKit, QRCoder, Bogus

## Project Structure

- `API/` — Web API entry point, controllers, middleware, and configuration
- `Core/` — Domain entities, interfaces, and core business abstractions
- `Infrastructure/` — EF Core `DbContext`, migrations, data seeding, repositories, and external service implementations
- `VoluNet.sln` — Visual Studio / .NET solution file

## Getting Started

1. **Prerequisites:**
   - [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
   - SQL Server & Redis (configured in `API/appsettings.json` or user secrets)

2. **Restore and run:**
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project API
   ```

3. **API Documentation:**
   Once running in development mode, open the Swagger UI to explore and test the available endpoints.
