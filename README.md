# BookReview API (.NET Web API)

This is the backend for the BookReview platform, following industry standards and conventions.

## Project Structure (Clean Architecture)

- BookReviewApi.Domain/        # Domain entities, interfaces, business rules
- BookReviewApi.Application/   # Use cases, DTOs, application services
- BookReviewApi.Infrastructure/# Data access, repository implementations, external integrations
- BookReviewApi/               # Web API: controllers, DI, API models, startup/config
- BookReviewApi.Tests/         # Unit tests (xUnit, Moq)
- BookReviewApi.sln            # Solution file
- README.md

## Initial Setup Steps (Clean Architecture)

1. Create solution and projects:
   - `dotnet new sln -n BookReviewApi`
   - `dotnet new webapi -n BookReviewApi -o BookReviewApi`
   - `dotnet new classlib -n BookReviewApi.Domain -o BookReviewApi.Domain`
   - `dotnet new classlib -n BookReviewApi.Application -o BookReviewApi.Application`
   - `dotnet new classlib -n BookReviewApi.Infrastructure -o BookReviewApi.Infrastructure`
   - `dotnet new xunit -n BookReviewApi.Tests -o BookReviewApi.Tests`
   - `dotnet sln BookReviewApi.sln add BookReviewApi/BookReviewApi.csproj BookReviewApi.Domain/BookReviewApi.Domain.csproj BookReviewApi.Application/BookReviewApi.Application.csproj BookReviewApi.Infrastructure/BookReviewApi.Infrastructure.csproj BookReviewApi.Tests/BookReviewApi.Tests.csproj`

2. Add NuGet packages:
   - Entity Framework Core: `dotnet add BookReviewApi.Infrastructure/BookReviewApi.Infrastructure.csproj package Microsoft.EntityFrameworkCore`
   - PostgreSQL provider: `dotnet add BookReviewApi.Infrastructure/BookReviewApi.Infrastructure.csproj package Npgsql.EntityFrameworkCore.PostgreSQL`
   - Serilog: `dotnet add BookReviewApi/BookReviewApi.csproj package Serilog.AspNetCore`
   - Swagger: `dotnet add BookReviewApi/BookReviewApi.csproj package Swashbuckle.AspNetCore`
   - Moq: `dotnet add BookReviewApi.Tests/BookReviewApi.Tests.csproj package Moq`

3. Add project references:
   - Application → Domain
   - Infrastructure → Application, Domain
   - WebApi → Application, Infrastructure

4. Move code to appropriate layers:
   - Entities, interfaces → Domain
   - Use cases, DTOs, services → Application
   - DbContext, repository implementations → Infrastructure
   - Controllers, DI, API models → WebApi

5. Configure appsettings.json:
   - Add PostgreSQL connection string
   - Add Serilog and Swagger settings

6. Add Dockerfile:
   - Use official .NET SDK/runtime images
   - Expose port 80

7. Initialize git repository (already done)

## Docker Setup

### Example Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
# Copy solution and all projects
COPY ../BookReviewApi.sln ./
COPY ../BookReviewApi.Domain/ ./BookReviewApi.Domain/
COPY ../BookReviewApi.Application/ ./BookReviewApi.Application/
COPY ../BookReviewApi.Infrastructure/ ./BookReviewApi.Infrastructure/
COPY ./ ./BookReviewApi/
# Restore dependencies
RUN dotnet restore "BookReviewApi/BookReviewApi.csproj"
# Build
RUN dotnet build "BookReviewApi/BookReviewApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "BookReviewApi/BookReviewApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BookReviewApi.dll"]
```

### Build and Run
```bash
docker build -t bookreview-api .
docker run -p 80:80 bookreview-api
```

## Example appsettings.json (snippet)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=bookreview;Username=youruser;Password=yourpassword"
  },
  "Serilog": {
    "MinimumLevel": "Information"
  },
  "Swagger": {
    "Enabled": true
  }
}
```

## Next Steps
- Implement authentication, book, review, and other APIs as per tasks.
- Follow clean architecture and SOLID principles.
- Use dependency injection for services.
- Document API endpoints with Swagger.
