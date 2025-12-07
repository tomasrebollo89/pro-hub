# pro-hub

This repository contains the ProHub API.

## Prerequisites

1. .NET 10 SDK installed — verify with:
   ```sh
   dotnet --version
   ```
2. (Optional but recommended) EF Core CLI:
   ```sh
   dotnet tool install --global dotnet-ef
   ```

## Important files & symbols
- [`ProHubDbContext`](src/ProHub.Infrastructure/Persistence/ProHubDbContext.cs)
- [`DependencyInjection.AddInfrastructure`](src/ProHub.Infrastructure/DependencyInjection.cs)
- [`DependencyInjection.AddApplication`](src/ProHub.Application.Commands/DependencyInjection.cs)
- [src/ProHub.API/Program.cs](src/ProHub.API/Program.cs)
- [src/ProHub.API/appsettings.Development.json](src/ProHub.API/appsettings.Development.json)
- [src/ProHub.Infrastructure/Migrations](src/ProHub.Infrastructure/Migrations)

## Setup & run (development)

1. Clone the repository and navigate into it:
   ```sh
   git clone <repo-url>
   cd pro-hub
   ```

2. Configure the connection string
   - By default the development connection is set in [src/ProHub.API/appsettings.Development.json](src/ProHub.API/appsettings.Development.json). Edit that file if you want a different path for the SQLite DB (the default points to `prohub.db`).
   - The `AddInfrastructure` registration reads the `DefaultConnection` in [`DependencyInjection.AddInfrastructure`](src/ProHub.Infrastructure/DependencyInjection.cs).

3. Apply EF Core migrations (creates the SQLite DB)
   - If you installed the global EF tool:
     ```sh
     dotnet-ef database update --project src/ProHub.Infrastructure --startup-project src/ProHub.API
     ```
   - Or using `dotnet ef` (after installing as a tool):
     ```sh
     dotnet ef database update --project src/ProHub.Infrastructure --startup-project src/ProHub.API
     ```
   - Migrations are present in [src/ProHub.Infrastructure/Migrations](src/ProHub.Infrastructure/Migrations).

4. Build the solution:
   ```sh
   dotnet build
   ```

5. Run the API (Development environment uses appsettings.Development.json)
   ```sh
   # from repo root
   export ASPNETCORE_ENVIRONMENT=Development   # macOS / Linux
   # set ASPNETCORE_ENVIRONMENT=Development    # Windows PowerShell
   dotnet run --project src/ProHub.API
   ```
   - The app entry is [src/ProHub.API/Program.cs](src/ProHub.API/Program.cs).
   - Swagger will be available when running in Development.

6. Run tests:
   ```sh
   dotnet test
   ```

## Notes & troubleshooting

- The DbContext is implemented in [`ProHubDbContext`](src/ProHub.Infrastructure/Persistence/ProHubDbContext.cs). It will use the connection string configured by the DI registration in [`DependencyInjection.AddInfrastructure`](src/ProHub.Infrastructure/DependencyInjection.cs) or fall back to `Data Source=prohub.db` in `OnConfiguring`.
- If migrations fail, ensure the startup project is correct (`--startup-project src/ProHub.API`) so EF can pick up the correct configuration and assemblies.
- If you change connection strings, update [src/ProHub.API/appsettings.Development.json](src/ProHub.API/appsettings.Development.json) or environment variables accordingly.

## Helpful endpoints

- Authentication endpoints are implemented in [src/ProHub.API/Controllers/AuthController.cs](src/ProHub.API/Controllers/AuthController.cs):
  - POST /api/auth/registerclient
  - POST /api/auth/registerprofessional

Happy hacking!