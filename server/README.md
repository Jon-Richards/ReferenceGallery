# ReferenceGallery Server

A Blazor Web App built with .NET 10, featuring Interactive Server rendering and
a fixed single-account login backed by a secure ASP.NET Core authentication
cookie.

## Project Structure

* `src/Website` — Main Blazor Web App
  * `Components/` — Razor components for pages, layouts, and authentication
    * `Account/` — Fixed-account login and login redirect components
    * `Layout/` — Main layout, navigation menu, and reconnection modal
    * `Pages/` — Application pages (Auth, Counter, Home, Weather, etc.)
  * `Data/` — Entity Framework Core data access layer
    * `ApplicationDbContext.cs` — Database context
  * `Authentication/` — Fixed-account configuration and credential validation
  * `Properties/` — Launch settings and configuration
  * `wwwroot/` — Static web assets (CSS, favicon, Bootstrap libraries)
  * `Program.cs` — Application entry point and service configuration
  * `appsettings.json` — Configuration settings
  * `appsettings.Development.json` — Development-specific settings
  * `Website.csproj` — Project file (targets .NET 10.0)

* `tests/Website.Tests` — xUnit test suite
  * Unit tests and integration tests for the application

## Prerequisites

* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* [Python 3.8+](https://www.python.org/downloads/) (for pre-commit hooks)

## Getting Started

1. **Clone the repository:**
   ```bash
   git clone <your-repo-url>
   cd server
   ```

2. **Configure the fixed account:**
   Copy `.env.example` to `.env` in `src/Website/`:
   ```bash
   cp src/Website/.env.example src/Website/.env
   ```
   Replace both placeholder values in `src/Website/.env`.

   The server refuses to start when either variable is missing or blank:
   ```env
   REFERENCEGALLERY_AUTH_USERNAME=your_username
   REFERENCEGALLERY_AUTH_PASSWORD=replace_with_a_strong_password
   ```
   Process environment variables take precedence over `.env`.

3. **Initialize pre-commit hooks** (one-time setup):
   ```powershell
   .\setup-hooks.ps1
   ```
   Or if you have `pre-commit` already installed:
   ```bash
   pre-commit install
   ```

4. **Run the application:**
   ```bash
   dotnet run --project src/Website
   ```

   The application will be available at `https://localhost:5001`

No database user or account registration is required. The configured username
and password are the only credentials accepted by the application.

### Deployment Configuration

Place `.env` beside the published application, or provide these process
environment variables to the server:

```text
REFERENCEGALLERY_AUTH_USERNAME
REFERENCEGALLERY_AUTH_PASSWORD
```

Do not put real credentials in `appsettings.json`. Process environment variables
take precedence over values loaded from `.env`.

## Running Tests

Execute the xUnit test suite from the server directory:

```bash
dotnet test
```

## Code Linting

The project uses StyleCop and Roslynator analyzers to enforce C# code style and best practices. Linting runs automatically during the build process.

### Running Analysis

Build the solution (automatically runs linting):
```bash
dotnet build
```

Force a clean rebuild with fresh analysis:
```bash
dotnet build --no-incremental
```

Clean build artifacts:
```bash
dotnet clean
```

### Configuration

Code style rules are defined in `.editorconfig` and enforced by:
- **StyleCop.Analyzers** — C# code style conventions
- **Roslynator.Analyzers** — Advanced code quality and best practices

Both analyzers run automatically during compilation and report issues as warnings or suggestions based on the configured severity levels.

### Pre-commit Hooks

Linting and testing run automatically before each commit via the pre-commit framework. Commits are blocked if:
- Build fails (code style violations)
- Tests fail

**Setup** (after cloning):
```powershell
.\setup-hooks.ps1
```

This installs the pre-commit framework and initializes hooks to run `dotnet build` and `dotnet test` on each commit.

**Bypass hooks** (use with caution):
```bash
git commit --no-verify
```
