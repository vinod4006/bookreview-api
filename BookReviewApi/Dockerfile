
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
