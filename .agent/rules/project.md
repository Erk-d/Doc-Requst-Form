# Doc Request Form — Project Rules

## Overview

A WPF desktop application for creating and managing engineering change requests (ECN, DEV, EWR). Built with .NET 10, C#, and Entity Framework Core with SQLite. Integrates with Wrike for task management.

## Project Structure

```
Doc Request Form/
├── DesktopApp/                  ← Main WPF application (this is the active project)
│   ├── DesktopApp.csproj        ← .NET 10, WPF, win-x64, self-contained publish
│   ├── App.xaml / App.xaml.cs   ← Startup, DI container, global error handling
│   ├── appsettings.json         ← Connection strings, Wrike settings
│   │
│   ├── Models/
│   │   ├── RequestModel.cs      ← Unified model used by EF Core (all request types)
│   │   ├── ChangeNoticeBase.cs  ← Abstract base for ECN/DEV (shared ~40 properties)
│   │   ├── EcnRequest.cs        ← ECN-specific model (inherits ChangeNoticeBase)
│   │   ├── DevRequest.cs        ← DEV-specific model (inherits ChangeNoticeBase)
│   │   └── EwrRequest.cs        ← Engineering Work Request model (standalone)
│   │
│   ├── Data/
│   │   └── AppDbContext.cs      ← EF Core DbContext (SQLite)
│   │
│   ├── Migrations/              ← EF Core migrations
│   │
│   ├── Services/
│   │   ├── RequestService.cs    ← CRUD operations for all request types
│   │   ├── AccessImportService.cs ← Import EWR data from legacy Access DB (ewrfile.mdb)
│   │   ├── WrikeService.cs      ← Wrike API integration (create tasks, etc.)
│   │   └── SecureStorageService.cs ← DPAPI-encrypted secret storage (Wrike token)
│   │
│   ├── Windows (XAML + Code-Behind):
│   │   ├── LandingWindow.xaml   ← Entry point / navigation hub
│   │   ├── DashboardWindow.xaml ← Tabbed view (EWR tab, ECN/DEV tab) with DataGrids
│   │   ├── EcnRequestWindow.xaml ← ECN/DEV form with classifications, impacts, disposition
│   │   └── EngineeringRequestWindow.xaml ← EWR form
│   │
│   └── bin/Debug/net10.0-windows/win-x64/  ← Debug build output
│
├── ewrfile.mdb                  ← Legacy Access database (source for EWR imports)
├── backlog.md                   ← Planned features and future ideas
└── .agent/                      ← Agent configuration (rules, workflows)
```

## Tech Stack

- **Framework**: .NET 10 (WPF, win-x64)
- **Language**: C# with nullable enabled
- **Database**: SQLite via Entity Framework Core 10
- **Logging**: Serilog (file sink, rolling daily)
- **Legacy Data**: OLE DB for Access (.mdb) imports
- **Security**: DPAPI via System.Security.Cryptography.ProtectedData
- **External API**: Wrike (REST, bearer token auth)

## Architecture Notes

- Uses **Dependency Injection** (`Microsoft.Extensions.DependencyInjection`)
- All services and windows are registered in `App.xaml.cs → ConfigureServices()`
- Database auto-migrates on startup (`db.Database.Migrate()`)
- Wrike bearer token is stored in DPAPI-encrypted secure storage (migrated from appsettings.json)
- Request types: `ECN`, `DEV`, `EWR` — stored in `RequestModel.RequestType`
- `ChangeNoticeBase` is the abstract base for ECN/DEV, reducing duplication

## Common Commands

- **Build**: `dotnet build` (from `DesktopApp/` directory)
- **Run**: `dotnet run` (from `DesktopApp/` directory)
- **Publish (standalone exe)**: `dotnet publish -c Release -r win-x64 --self-contained`
- **Add Migration**: `dotnet ef migrations add <Name>` (from `DesktopApp/`)
- **Update Database**: `dotnet ef database update` (from `DesktopApp/`)

## Important Conventions

- Always build from the `DesktopApp/` directory, NOT the root `Doc Request Form/` directory
- The root directory also has a `Doc Request Form.csproj` (legacy Blazor project) — **ignore it**
- When editing XAML, be careful with styles — a bad style can cause `XamlParseException` on startup
- Test builds after making changes: `dotnet build 2>&1 | Select-Object -Last 20`
- Check `backlog.md` for planned features before starting new work
