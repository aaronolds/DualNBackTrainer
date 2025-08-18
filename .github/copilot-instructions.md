# AI Coding Agent Instructions for DualNBackTrainer

## Project Overview

This is a **dual-layered cognitive training application** with a Blazor WebAssembly frontend consuming an ASP.NET Core Web API backend. The architecture implements a **repository pattern with dual database providers** (SQLite for development, SQL Server for production) and is designed for **Azure cloud deployment** with Infrastructure as Code (Bicep).

## Architecture Essentials

### Dual Environment Data Strategy
- **Development**: SQLite with local file storage (`DualNBackTrainer.Server/Data/app.db`)
- **Production**: Azure SQL Database with Entity Framework migrations
- **Provider switching**: Handled automatically in `Program.cs` based on `IsDevelopment()`
- **Database seeding**: Automatic via `DatabaseSeeder` service on application startup

### Service Layer Architecture
**Frontend Services**: 
- `IApiService` - HTTP communication with backend (configurable base URL via `ApiSettings`)
- `IGameStorageService` - Hybrid storage (localStorage + backend API sync)
- `IGameService` - Core game logic and state management
- **Pattern**: All services use interface abstraction with DI registration in `Program.cs`

**Backend Repositories**:
- Repository pattern: `IUserRepository`, `IUserSettingsRepository`, `IGameSessionRepository`, `IStatisticsRepository`
- **Critical**: All repositories use `async/await` with EF Core navigation properties (`Include()`)
- **Database context**: `ApplicationDbContext` with relationship configuration in `OnModelCreating`

### Frontend-Backend Communication
- **Configuration-driven API calls**: Base URL configured via `ApiSettings` in `appsettings.json`
- **Environment-aware CORS**: Development allows localhost, production uses `AllowedOrigins` configuration
- **DTO pattern**: Controllers use `SettingsDto` classes separate from entity models
- **Error handling**: All API calls wrapped in try-catch with fallback to localStorage

## Critical Development Workflows

### Local Development Setup
```bash
# Always use these exact commands
./run.sh                    # Starts both frontend (5112) and backend (5000)
./build.sh                  # Builds both projects with validation
./stop.sh                   # Graceful shutdown of all processes
```

**Database Commands**:
```bash
# Backend migrations (from DualNBackTrainer.Server directory)
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Testing Strategy
- **Unit tests**: Service classes with NSubstitute mocking (`DualNBackTrainer.Tests/`)
- **Integration tests**: Full HTTP client testing (`DualNBackTrainer.IntegrationTests/`)
- **API tests**: Backend-only integration (`DualNBackTrainer.Server.Tests/`)
- **Test execution**: `dotnet test` (discovers all test projects automatically)

### Azure Deployment Workflow
```bash
# Infrastructure deployment (from infrastructure/ directory)
./deploy.sh                 # Interactive Bicep deployment with secure password prompt
./validate.sh               # Template validation without deployment

# Manual deployment alternative
az deployment group create --resource-group "rg-dualnback-dev" \
  --template-file main.bicep --parameters dev.bicepparam
```

## Project-Specific Patterns

### Configuration Management
- **Frontend**: `appsettings.json` + environment-specific overrides
- **Backend**: Uses `IConfiguration` with connection string switching
- **Azure**: Environment variables configured in Bicep `appSettings` arrays
- **Pattern**: All configuration injected via `IOptions<T>` pattern

### Game State Management
- **GameService**: Core game logic with `IDisposable` timer management
- **Storage**: Hybrid approach - localStorage primary, API backup with `IsBackendAvailableAsync()` checks
- **User Service**: Event-driven state updates with `OnUserChanged` event pattern

### Entity Relationships (Critical for DB operations)
```csharp
// Always use Include() for navigation properties
var user = await _context.Users
    .Include(u => u.Settings)
    .Include(u => u.GameSessions)
    .Include(u => u.Statistics)
    .FirstOrDefaultAsync(u => u.Id == userId);
```

### Async Patterns
- **All database operations**: Must be async with proper `await`
- **JSInterop calls**: Always async for localStorage/audio operations
- **HTTP clients**: Use `HttpClient.PostAsJsonAsync()` with custom `JsonSerializerOptions`

## Integration Points & Dependencies

### External Dependencies
- **Entity Framework Core 9.0.8**: Database operations with migration support
- **Blazor WebAssembly**: Frontend framework with JSRuntime for browser APIs
- **System.Timers**: Game timing logic (must dispose properly)
- **Azure CLI + Bicep**: Infrastructure management (auto-installed by deploy scripts)

### Cross-Component Communication
- **API Controllers**: Repository injection via constructor DI
- **Blazor Components**: Service injection via `@inject` directive
- **Game Logic**: Event-driven updates between GameService and UI components
- **Storage Sync**: Automatic background sync between localStorage and API

## Common Pitfalls & Solutions

### Database Context Issues
- **Problem**: Navigation properties not loaded
- **Solution**: Always use `.Include()` in repository methods
- **Problem**: Context disposed errors
- **Solution**: Repository pattern handles context lifecycle automatically

### CORS Configuration
- **Development**: Hardcoded localhost origins work automatically
- **Production**: Must configure `AllowedOrigins` array in Bicep `appSettings`
- **Testing**: Integration tests use `WebApplicationFactory` which bypasses CORS

### Environment Configuration
- **Local Development**: Uses `appsettings.Development.json` overrides
- **Azure Deployment**: Configuration set via Bicep template `appSettings` array
- **API Base URL**: Must match actual deployed App Service URL in production

This codebase emphasizes **clean architecture with clear separation of concerns**, **comprehensive testing at all layers**, and **cloud-first design** with Infrastructure as Code. When making changes, always test locally with `./run.sh` before Azure deployment.