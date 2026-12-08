# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.0.0] - 2026-12-08

### Changed
- **Breaking:** the database is now PostgreSQL instead of MySQL, with a new
  `InitialCreate` migration and Npgsql connection strings. See
  `docs/UPGRADING.md`.
- EF Core upgraded from 9 to 10.
- Database registration moved to `ExtensionMethods/DatabaseExtensions.cs`.
- `CreatedAt` and `UpdatedAt` are stored and returned in UTC.
- `deploy-cloudrun.yml` caps the Cloud Run deploy at `--max-instances=2`.
- `docs/DEPLOYMENT.md` notes that the demo deployment requires a GCP billing
  account despite running inside the always-free tier.

### Fixed
- `CONTRIBUTING.md`'s local API test setup command now starts `sendgridmock`
  instead of `mailpit`, matching the default email sender and CI.

## [1.2.5] - 2026-09-22

### Changed
- `DGates.Identity.Jwt2Fa` bumped to `1.1.2`.
- `DGates.Identity.NotificationProviders` bumped to `1.1.1`.

## [1.2.4] - 2026-09-21

### Changed

- `deploy-cloudrun.yml`'s GCP project/region/service/repository and Workload Identity
  Federation values moved from hardcoded to Actions variables (`GCP_PROJECT_ID`,
  `GCP_REGION`, `CLOUD_RUN_SERVICE`, `ARTIFACT_REGISTRY_REPOSITORY`,
  `WORKLOAD_IDENTITY_PROVIDER`, `DEPLOY_SERVICE_ACCOUNT`). The deploy job now skips
  cleanly when `GCP_PROJECT_ID` is unset.
- The demo banner's repository link in `deploy-cloudrun.yml` now derives from
  `github.repository` instead of a hardcoded URL.
- The demo banner is now opt-in via the `DEMO_BANNER_ENABLED` variable.
- README restructured — demo-first, features grouped, package ecosystem section added;
  detailed reference content (JWT/notification/database config, customization table,
  upgrade notes) moved to `docs/`.

## [1.2.3] - 2026-09-18

### Added

- CodeQL static analysis (`.github/workflows/codeql.yml`), covering both `csharp` and
  `javascript-typescript` — GitHub's own dataflow-based analyzer, run independently of
  SonarQube Cloud. Path exclusions mirror the existing Sonar exclusion list. Runs on push
  to `main`/`release/**`, on PRs, weekly on a schedule, and via `workflow_dispatch`. A
  CodeQL badge was added to the README alongside the existing CI/Sonar ones.
- Test coverage for `UserController.Put`'s generic-500 catch block, via a throwing
  `IAuthCoreService` fake and a `CreateClientWithThrowingAuthService()` factory helper,
  and for `RolesController.Get`. On the client, new or extended specs for `AccountService`,
  `RegisterUserComponent`, `ProfilePersonalInfoComponent`, `AdminPersonalInfoComponent`,
  `EnableTwoFaPhoneComponent`, and `NavigationSidenavComponent`.
- Further test coverage: `Repository<T>` and `DbSeeder`'s admin-seeding branch on the API
  side, both exercised against the real disposable test database rather than mocked. On
  the client, new or extended specs for `UserService`, `AddressService`,
  `LoginComponent`'s 2FA-required paths, `TwoFaRootComponent`'s enable/disable flow,
  `UpdatePasswordComponent`, `RegisterComponent`, `EditUserComponent`,
  `EmailConfirmationComponent`, `AdminSecurityInfoComponent`, `EnableTwoFaEmailComponent`,
  `LoginTwoFactorComponent`, `ListUsersComponent`, `EnableAuthenticatorComponent`, and
  `EnableTwoFaRootComponent`.

### Changed

- `DGates.Identity.NotificationProviders` bumped to `1.1.0` — CI/tooling only on the
  package side (SonarQube Cloud wiring, a `NuGet/login` SHA pin, and interface-alignment/
  logging cleanup), no API changes.
- `DGates.Identity.Jwt2Fa` bumped to `1.1.0` — CI/tooling only on the package side
  (SonarQube Cloud wiring, static-analysis findings cleanup), no API changes. Verified
  against the real published release: full unit/integration suite and full Playwright
  e2e suite both green.

### Fixed

- `UserController.Put`'s two log statements sanitize `request.Id` (strip `\r`/`\n`) before
  logging it, closing a residual log-forging gap CodeQL's `cs/log-forging` caught -
  switching these to structured-logging placeholders in an earlier release addressed
  Sonar's interpolation rule, but the app's default plain-text console formatter still
  renders newlines in parameter values unescaped, so a malicious `Id` could inject a
  fake-looking log entry either way.

## [1.2.2] - 2026-09-15

### Added

- SonarQube Cloud static analysis for the API project, wired into CI's `api` job via
  `dotnet-sonarscanner` and gated on the quality gate result. Replaces Automatic Analysis,
  which never covered `.cs` files. CI now writes the quality gate result to the job summary,
  and a quality gate badge was added to the README.
- Test coverage reporting to SonarQube Cloud: `dotnet test --collect:"XPlat Code Coverage"`
  for the API, `ng test --coverage` for the client, both fed into the scan via
  `sonar.cs.cobertura.reportsPaths`/`sonar.javascript.lcov.reportPaths`.
- CI now also runs on pushes to `release/**` branches, not just `main` - a release branch
  merge gets scanned automatically instead of needing a manual `workflow_dispatch` run.

### Changed

- The scanner now runs from the repo root instead of `api/`, so the scan also covers
  `client/` - it was silently missing entirely before. `wwwroot` (leftover pre-Angular-
  migration scaffold assets, not the real SPA) and `e2e/` (test-only) are excluded from
  analysis.

### Fixed

- SonarQube Cloud CI steps failed the entire `api` job (not just skipped the scan) on a
  generated repo without a `SONAR_TOKEN` - now gated on it being set. Project key/org moved
  from hardcoded literals to `SONAR_PROJECT_KEY`/`SONAR_ORG` repo variables.
- Resolved the real findings from `main`'s first full analysis: pinned two GitHub Actions
  to commit SHAs, pinned and hardened the `aiven-client` pip install, stopped expanding
  secrets directly in `run:` blocks, added `--ignore-scripts` to `npm ci`, switched the
  container to a non-root user, and fixed log injection via unsanitized input in two log
  statements in `UserController.cs`.
- `workflow_dispatch` runs weren't picking up the branch name (a SonarScanner limitation),
  silently analyzing as if there were no branch at all - now passed explicitly for any
  non-PR trigger.
- Vitest was writing its own job summary for the coverage-only client run inside the `api`
  job, showing up misleadingly under "API build & test" instead of "Client build & test".
- Three remaining SonarQube Cloud vulnerability findings in `ci.yml` itself, missed in the
  earlier pass: `--ignore-scripts` added to the `client` and `e2e` jobs' `npm ci`, and the
  `e2e` job's Chromium install now invokes the local Playwright binary directly instead of
  `npx`.
- `styles.scss`'s legacy `@import` came after `@use`, invalid CSS import ordering - since
  Dart Sass requires `@use` first, the fix is `@use`-ing Bootstrap's CSS too rather than
  reordering (which fails to compile).

## [1.2.1] - 2026-09-04

### Added

- README now links to the live Cloud Run demo, plus the SendGrid/Twilio mock
  inboxes it uses, near the top instead of buried in Deployment.
- Demo banner now links directly to the mock email/SMS inboxes
  (`DEMO_MOCK_EMAIL_URL`/`DEMO_MOCK_SMS_URL` build args) so visitors can find
  their confirmation/2FA codes without leaving the page.

## [1.2.0] - 2026-09-01

### Added

- A GitHub Actions pipeline (`.github/workflows/deploy-cloudrun.yml`) that
  builds the single-process image and deploys it to Google Cloud Run,
  triggered by pushing a `v*` tag rather than merging to `main` - lets a
  deploy be cut from any branch independent of when something actually
  merges. Authenticates via Workload Identity Federation scoped to this
  exact repo, no static service-account keys. See `docs/DEPLOYMENT.md` for
  the pipeline's Cloud Run free-tier ceiling and the GCP/WIF/secrets setup
  needed to point this workflow at a different project when deploying a
  generated copy of this template.
- A version footer showing the deployed git tag, baked into the image at
  Docker build time (not a backend API) - empty by default, so local/CI
  builds show nothing.
- An optional demo banner linking back to the template repo, same
  build-time mechanism as the version footer - off by default, so a
  generated copy of this template doesn't silently ship "this is a demo"
  branding on someone's real app. See `docs/DEPLOYMENT.md`.

### Changed

- Default email sender switched from SMTP (Mailpit) to SendGrid. Raw SMTP
  can't be reached over Cloud Run's single-port HTTP ingress - SendGrid's
  REST-based provider works the same way in local dev and on Cloud Run,
  matching the pattern Twilio SMS already used. Local dev's quickstart
  command and mocks updated accordingly; SMTP/Mailpit remains available as
  an alternate provider.

### Fixed

- A flaky Authenticator/TOTP e2e test: the enrollment secret renders
  asynchronously into the DOM, and the test could read it before that
  finished, generating a code from an empty string that the server
  correctly rejected.

## [1.1.0] - 2026-08-23

### Added

- Show/hide toggle on every password field (login, register, password reset,
  update-password) - useful on its own, and makes the strength checklist next to
  the new-password field actually easy to verify against.
- A dismissible nudge on login suggesting 2FA setup, for accounts that don't have it
  configured and aren't required to (`is2FaRequired: true` already has its own,
  separate forced-setup flow, unaffected by this). Previously the only place this was
  ever surfaced was a since-removed, unconditional link on the email-confirmation page
  that never actually worked. Controlled by a new `show2FaBanner` flag alongside
  `is2FaRequired`, so a template consumer has a real third option: mandatory, optional
  with a nudge, or optional and silent. Dismissing persists via localStorage so it
  doesn't reappear every login once acknowledged. Scoped to session/localStorage state
  rather than a true "first login" check deliberately - the latter would mean adding a
  new `DGates.Identity.Jwt2Fa` capability interface and version bump for a fairly
  small payoff.
- The 2FA nudge banner's link now takes the user straight into 2FA setup - deep-linking
  to the Profile page's "Password and Security" tab and auto-starting the enable flow,
  instead of dropping them on the default "Personal" tab with no indication of where to
  click. Deliberately doesn't reuse the `/enable2fa/:email` route: that page is also the
  forced first-login flow for accounts where 2FA is mandatory, and assumes a fresh
  re-login on completion (its "Click here to login" link) - wrong assumptions for an
  already-authenticated user optionally enabling 2FA from their profile.
- A Playwright end-to-end suite (`/e2e`), running in CI against the real, containerized
  app rather than mocks. Covers registration/email confirmation, the route guards,
  password management (change while authenticated, forgot-password reset via email),
  all three 2FA enrollment/login flows (Authenticator, Email, SMS), and admin user
  management (paginated list, profile/role edits sourced from the live roles endpoint,
  deactivate/reactivate). Several regressions from the Jwt2Fa swap (a broken
  2FA-required redirect, a bypassable 2FA-required guard - see Fixed below) were only
  ever caught by manual testing; nothing committed to the repo exercised the client's
  routing/guard/session wiring end to end the way this does. Switching to SMS from an
  already-enabled 2FA method and the `is2FaRequired: true` build path are intentionally
  left out of this batch - the former needs a released fix from `DGates.Identity.Jwt2Fa`,
  the latter a second CI build config.
- A "Resend Setup Link" action on the admin Security tab, shown once an admin-created
  user's email is confirmed but they never set a password - the account-creation
  email's own link is single-use, so if it's abandoned partway through (email
  confirms, password form never submitted), the existing "Resend" button can't help
  either, since it's gated on the email being unconfirmed. Reuses the existing public
  `forgotpassword` endpoint rather than needing a new one. Bumped
  `DGates.Identity.Jwt2Fa` to `1.0.0-beta.5`, which is what makes the resent link carry
  the same first-login framing (`isFirstLogin=true`) as the original account-creation
  email, instead of looking like a generic password reset.

### Changed

- **Auth/JWT/2FA logic extracted to `DGates.Identity.Jwt2Fa`.** Register, login,
  the password/email lifecycle, admin user management, and multi-channel 2FA
  enrollment/verification are now consumed as a NuGet dependency
  ([`DGates.Identity.Jwt2Fa`](https://github.com/dgates82/DGates.Identity.Jwt2Fa))
  instead of implemented locally. A generated repo predating v1.1.0 needs a config
  migration step before upgrading: `appsettings.json`'s JWT section is renamed and
  reshaped (`JwtConfigs` → `Jwt2FaConfig`, PascalCase keys, plus a new
  `Jwt2FaAuthCoreConfig` block) - see the migration callout in [JWT
  Configuration](README.md#jwt-configuration). The runtime auth flows themselves
  (what a user experiences in the browser) are unchanged.
- The password-reset/setup form (`/forgot-password/reset`, `/email-confirmation/reset`)
  no longer has an email field - it never added any security (the reset token is
  already bound to a specific account server-side), just friction: an admin-created
  user's setup page had it pre-filled, everyone else had to type it in. The account is
  now identified by `userId`, carried on the link the same way it already was for
  email confirmation. Bumps `DGates.Identity.Jwt2Fa` to `1.0.0`.

### Fixed

- Assignable roles now come from `GET api/admin/roles` (backed by `RoleManager`)
  instead of a hardcoded list in `environment.ts`. The two had drifted: the admin
  role dropdown offered "Tech"/"Manager", but `DbSeeder` only ever created "Admin",
  so assigning either threw an unhandled error. `DbSeeder` now seeds the app's
  business roles too, and is the one place to edit them. Found while deciding what
  stays local to the app versus moves into `DGates.Identity.Jwt2Fa` during the
  extraction above - role definitions are app-specific business data, so the new
  endpoint lives here, not in the package.
- The admin-created-user first-login page now shows "Create Your Password" instead
  of "Password Reset", and pre-fills the email field instead of leaving it blank.
  The header was hardcoded regardless of `isFirstLogin`, and the email field was
  never populated because `EmailConfirmationPath` never asked for the `{email}`
  token Jwt2Fa's `BuildUrl` supports - the link never carried an email address to
  begin with.
- Setting a password for the first time (admin-created user) no longer redirects to
  2FA enrollment. That redirect never had anything to authenticate with -
  `ResetPasswordAsync` doesn't establish a session the way login does - so it was
  removed rather than gated: `login.component.ts`'s `onLoginResponse()` already
  enforces `is2FaRequired` correctly, with a real session, the next time this user
  actually logs in.
- A user required to complete 2FA setup (`is2FaRequired: true`) can no longer bypass
  it by clicking Home/Profile/Users in the sidebar. `login.component.ts` already
  redirected to `/enable2fa` on login, but nothing stopped navigating away from there
  afterward - a new `twoFaRequiredGuard`, applied alongside `AuthGuard` on `/home`,
  `/profile`, and the admin routes, now bounces back to `/enable2fa/:email` until the
  account actually has 2FA configured. The sidebar itself still showed as normal while
  2FA setup was pending, only to bounce the user straight back on click -
  `navigation-sidenav.component.ts` now closes it entirely under the same condition
  the guard checks, the same way it already does while logged out.
- `/enable2fa/:email` had no route guard at all, so an unauthenticated visitor could
  land on it directly and see a broken-looking enrollment page (every action on it
  fails server-side - `enableauthenticator`/`verifyauthenticator` require a valid
  token, and `sendtwofacode`'s own self-or-admin check rejects an anonymous caller -
  so nothing was actually exploitable, just a confusing error instead of a redirect).
  Added `AuthGuard` to the route, matching every other authenticated page.
- Completing mandatory 2FA setup (`is2FaRequired: true`) via email, SMS, or
  authenticator no longer redirect-loops back to `/enable2fa` when clicking "Click
  here to login" or refreshing. None of the three enrollment success handlers ever
  updated the locally cached user's `twoFactorEnabled`/`twoFactorMethod`, so
  `twoFaRequiredGuard` (added above, for #82) kept reading the stale cached value and
  bouncing back to setup - a regression that guard exposed rather than caused, since
  nothing checked that value on `/home` before it existed. Each handler now calls
  `updateStoredUser` with the enrolled method, matching the pattern already used for
  the SMS handler's phone-number update.
- The sidenav no longer stays permanently hidden after completing mandatory 2FA
  setup. `NavigationSidenavComponent` only recomputes `twoFaSetupRequired` (which
  drives whether the sidenav is shown) when `AccountService.authChanged` emits, but
  nothing emitted it after 2FA enrollment completed - the sidenav is a persistent
  app-shell component that isn't re-instantiated on the `/enable2fa` -> `/home`
  navigation, so it never re-checked. `EnableTwoFaRootComponent.onTwoFaEnabled` now
  calls `sendAuthStateChangeNotification` after enrollment succeeds.
- Completing mandatory 2FA setup no longer shows the sidenav alongside a "Continue to
  your account" confirmation screen. `EnableTwoFaRootComponent.onTwoFaEnabled` notified
  the sidenav to reopen in the same handler that displayed that confirmation message,
  so both appeared at once while the user was still on the enrollment page. It now
  navigates straight to `/home` on success, with a SweetAlert2 success notification
  (matching the pattern used elsewhere in the app) firing alongside the navigation
  instead of a static confirmation page.
- The Profile page's 2FA toggle is now disabled (with an explanatory tooltip) when
  `twoFaMethods` is empty, matching the existing disable pattern already used for
  `is2FaRequired`. Previously it stayed enabled with nothing configured to enable -
  turning it on rendered the enrollment screen with no method to show, leaving the
  toggle stuck on "Enabling..." with no way to proceed.
- `allowSelfRegister: false` now actually blocks self-registration. It previously
  only hid the "Register" link on the login page - the `/register` route itself had
  no corresponding guard, so a direct visit still rendered a fully working
  registration form regardless of the flag. A new `allowSelfRegisterGuard`
  redirects to `/login` when the flag is off, matching the pattern already used for
  `LoginGuard`/`twoFaRequiredGuard`.
- `is2FaRequired: true` with an empty `twoFaMethods` list now fails loudly at
  startup instead of silently locking every user out. That combination left
  `twoFaRequiredGuard` forcing everyone through 2FA setup with no way to skip it
  and no method for the setup screen to show - a self-contradictory config, not a
  runtime edge case, so a new `provideAppInitializer` check throws a clear error
  rather than letting it surface as a broken UI a developer has to debug from
  scratch. `main.ts`'s bootstrap failure handler now also renders that error
  directly on the page instead of only logging it - a blank screen with nothing
  but a console message was easy to miss entirely.
- A `twoFaMethods` config with exactly one method no longer leaves the 2FA
  enrollment screen blank. `EnableTwoFaRootComponent.ngOnInit`'s single-method
  branch only logged instead of setting the matching `show*` flag, so a
  template consumer configured with just one method saw nothing when a user
  tried to enroll - now it routes straight into that method's flow, the same
  way the multi-method chooser already does per selection.

### Security

- Bumped `DGates.Identity.Jwt2Fa` to `1.0.0`, which requires the caller to be
  the target account or hold the admin role on `changepassword` - previously any
  authenticated user could change a different account's password given that
  account's current password, since the endpoint only required some valid JWT
  rather than the target's own.

## [1.0.0] - 2026-08-04

### Added

- SMS-based 2FA (Twilio), with a local mock for testing without a real account
- Configurable required profile fields and a shared password-strength component
- XML doc comments across the API, wired into Swagger

### Changed

- Restructured repo into sibling `/api` and `/client` folders, off the legacy
  nested-SPA-template layout
- Upgraded to .NET 10 and Angular 21 (standalone components)
- Replaced DataTables with Angular Material's `MatTable`
- Notification sender registration switched to an `AddXyz()` DI pattern,
  backed by the extracted `DGates.Identity.NotificationProviders` package
  (now on its stable `1.0.0` release)
- Local SMS mock (`smsmock`) now pulls the prebuilt `twilio-mock` image from
  `dgates-mock-servers` instead of building a hand-rolled mock in this repo
- Added optional `sendgridmock`/`postmarkmock`/`localstack` (SNS) services to
  `docker-compose.yml`, with matching `BaseUrlOverride`/`ServiceUrlOverride`
  defaults, so every implemented notification provider can be developed
  against locally, not just the two wired up by default

### Removed

- Unused scaffolded Identity Razor Pages and dead controller actions

### Fixed

- Client-side routes no longer 404 on a hard refresh (SPA fallback route)
- `AddIdentity` was silently overriding JWT bearer as the default auth scheme,
  causing spurious 401s on authenticated endpoints

### Security

- `PasswordHash`/`SecurityStamp` no longer leak to the client via the JWT
