# Single-Account Login Implementation Plan

## Goal

Replace ASP.NET Core Identity and the account-management UI with one fixed
username/password account configured outside source control. The home page will
be protected, so an unauthenticated visitor will be sent directly to the login
screen. The login will use a secure ASP.NET Core authentication cookie.

## Non-Goals

- Creating, registering, renaming, or deleting accounts
- Password reset or email confirmation flows
- Two-factor authentication or passkeys
- External login providers
- Storing the configured password in SQLite or in application source
- Multi-user authorization roles

## Current State

The server is a Blazor Web App using:

- ASP.NET Core Identity through `Microsoft.AspNetCore.Identity`
- `ApplicationUser` and `ApplicationDbContext` backed by SQLite
- A login page, registration page, passkeys, password reset, and account
  management pages
- `AuthorizeRouteView` with a redirect to `/Account/Login`
- Identity endpoint mapping in `Program.cs`
- A public home page and public sample pages

The existing `/Account/Register` route and nav-link exposure conflict with the
single-account requirement.

## Configuration

Use one `.env` file in the server application's content root
(`server/src/Website/.env` for local development). The file should contain:

```env
REFERENCEGALLERY_AUTH_USERNAME=your_username
REFERENCEGALLERY_AUTH_PASSWORD=replace_with_a_strong_password
```

Rules:

- Add and use a NuGet `.env` loader such as `DotNetEnv`, loading
  `server/src/Website/.env` through `builder.Environment.ContentRootPath`.
- Process environment variables take precedence over values in `.env`.
- Treat missing, empty, or whitespace-only values as startup configuration
  errors. Do not start or expose a login page with fallback credentials.
- Trim the username when loading it, but do not trim or otherwise transform
  the password.
- Do not log credentials or include them in exception messages.
- Keep `.env` ignored by Git; the existing root `.gitignore` already ignores
  exact `.env` filenames. Add `.env.example` beside the application for
  discoverable variable names, with placeholder values only.
- For deployment, place `.env` beside the published application or provide the
  two prefixed variables through the server environment. Never copy real
  credentials into `appsettings.json`.

## Implementation

Each section below is a development phase. Update the phase status annotation
as work progresses:

- **Not started**
- **In progress**
- **Complete**
- **Blocked** (include the blocker in the section)

At completion, run the validation relevant to that phase and commit it as one
focused logical increment when practical. Follow `area: Description.` commit
message conventions and include the repository's co-author trailer. Multiple
small phases may be committed together only when they are closely coupled.

### Phase 1: Add a fixed-account configuration model

**Status: Not started**

**Commit checkpoint:** `server: Add fixed-account configuration.`

Add a small authentication configuration/options type under
`server/src/Website/Authentication/`, for example:

- `SingleUserOptions.cs`
- `FixedAccountCredentialValidator.cs`

Bind `REFERENCEGALLERY_AUTH_USERNAME` and
`REFERENCEGALLERY_AUTH_PASSWORD` into the options model during startup. Keep
startup validation in one method or class so configuration failures are explicit.

The validator should compare both credentials using constant-time-safe
comparisons. In particular, hash each password/input with SHA-256 and compare
the resulting fixed-size values with
`CryptographicOperations.FixedTimeEquals`. Return one generic error for an invalid
username or password.

### Phase 2: Replace Identity authentication

**Status: Not started**

**Commit checkpoint:** `server: Replace Identity authentication with cookies.`

In `Program.cs`, replace `AddIdentityCore<ApplicationUser>` and
`AddIdentityCookies` with cookie authentication:

```text
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(...)
```

Configure the cookie with:

- `LoginPath = "/Account/Login"`
- `AccessDeniedPath = "/Account/Login"`
- `Cookie.HttpOnly = true`
- `Cookie.IsEssential = true`
- `Cookie.SameSite = Lax`
- `Cookie.SecurePolicy = Always` in production
- A bounded sliding-expiration policy

Register authorization and the cascading authentication state. Replace the
existing `IdentityRevalidatingAuthenticationStateProvider` registration, because
it is Identity-specific, with the authentication-state integration appropriate
for the application's cookie principal.

Do not add account lockout or account lookup services. Authentication should
validate only the configured username and password.

### Phase 3: Implement the login page

**Status: Not started**

**Commit checkpoint:** `server: Simplify login for a single username.`

Simplify `Components/Account/Pages/Login.razor`:

- Keep only `Username` and `Password` inputs.
- Remove email validation, passkey controls, forgot-password links,
  registration links, 2FA, and external-provider UI.
- Preserve the existing antiforgery and form-post pattern.
- Use `HttpContext.SignInAsync` with a cookie principal containing the fixed
  username and a stable cookie-auth scheme claim.
- On success, return to a validated local `returnUrl`; otherwise redirect to `/`.
- Reject absolute and external `returnUrl` values. Use
  `NavigationManager.BaseUri`/path validation or `Url.IsLocalUrl`-equivalent
  logic rather than redirecting to an attacker-controlled URL.
- On failure, display `Invalid username or password.` without revealing which
  field was incorrect.

The username field label and input model should use "Username", not "Email".
Do not expose the configured password or any credential details in rendered
markup or logs.

### Phase 4: Protect application pages

**Status: Not started**

**Commit checkpoint:** `server: Require login for application pages.`

Add `@attribute [Authorize]` and the `Microsoft.AspNetCore.Authorization`
import to application routes that require authentication, including at least:

- `Components/Pages/Home.razor`
- `Components/Pages/Counter.razor`
- `Components/Pages/Weather.razor`
- `Components/Pages/Auth.razor`

For all future application routes, require `[Authorize]` unless the route is
explicitly public. Add `@using Microsoft.AspNetCore.Authorization` to the route
area or `_Imports.razor` as appropriate.

Keep `Routes.razor`'s existing `AuthorizeRouteView` redirect behavior. Make its
unauthorized target the simplified login page. Home should remain `/`; an
unauthenticated visit will therefore resolve to login and return to `/` after
successful authentication.

### Phase 5: Add logout and remove account flows

**Status: Not started**

**Commit checkpoint:** `server: Remove account creation and add logout.`

Replace the existing Identity logout endpoint usage with one minimal POST
logout endpoint or Razor handler that signs out of the cookie scheme and
redirects to `/Account/Login`.

Remove or no-op links for:

- Register
- Forgot password
- Resend confirmation
- Account management
- External login
- Passkeys
- 2FA and recovery codes

Remove `app.MapAdditionalIdentityEndpoints()` and the Identity token/provider
registration from `Program.cs`.

Delete or stop compiling unused account components for registration, password
reset, passkeys, external login, 2FA, and account management. No public route
should serve account creation.

Remove the now-unused Identity EF package and `ApplicationUser`/Identity base
types. Decide whether `ApplicationDbContext` remains for future application
data or becomes a regular EF Core `DbContext`; do not keep Identity tables as
part of this authentication design.

Also update `NavMenu.razor`:

- Remove the Register link.
- Replace Manage, Identity user-name, and passkey-related UI with a single
  Logout action.
- Keep application navigation behind authorization.

### Phase 6: Update server startup and docs

**Status: Not started**

**Commit checkpoint:** `server: Document single-account configuration.`

Update `Program.cs` to:

- Load `.env` before building `IConfiguration`
- Bind and validate fixed-account options
- Configure cookie authentication
- Configure authorization
- Add `UseAuthentication()` and `UseAuthorization()` before
  `UseAntiforgery()` and endpoint mapping
- Remove Identity migrations/endpoint setup

Update `server/README.md` with local `.env` setup and deployment environment
variable setup. Add a short section explaining that no database user or account
registration is required.

### Phase 7: Add authentication tests

**Status: Not started**

**Commit checkpoint:** `server: Test fixed-account authentication.`

Add focused tests in `server/tests/Website.Tests`:

1. Missing username or password configuration throws a startup/configuration
   validation error.
2. Correct username/password succeeds.
3. Wrong username, wrong password, and empty credentials fail.
4. Password is not compared in a way that depends on obvious string equality
   timing; test behavior, not timing measurements.
5. Unauthenticated requests to `/` return or redirect to login.
6. Authenticated requests to `/` succeed.
7. `/Account/Register` and reset/2FA/passkey account routes are not exposed.
8. Logout clears the cookie and redirects to login.
9. External and absolute `returnUrl` values are rejected or converted to `/`.

Use the existing xUnit project. Add integration-test infrastructure such as
`Microsoft.AspNetCore.Mvc.Testing` only if it is needed and intentional.

### Phase 8: Run final validation

**Status: Not started**

**Commit checkpoint:** Only commit if this phase produces documentation or
test fixes; otherwise record validation completion in the phase status and
do not create an empty commit.

Run the server build and tests from `server/`:

```text
dotnet build
dotnet test
```

Then perform a manual browser check:

1. Start the server with a valid `.env`.
2. Visit `/` in a logged-out browser.
3. Confirm the login page is the first page shown.
4. Confirm an invalid credential shows a generic error.
5. Confirm valid credentials reach `/`.
6. Confirm refresh and navigation remain authenticated.
7. Confirm logout returns to login.
8. Confirm `/Account/Register` is unavailable.

For deployment validation, start with the credentials supplied as process
environment variables and confirm the server starts with no `.env` file.
