# Personal Finance Tracker (.NET MAUI + Firebase)

## Phase 1: what's included
Solution skeleton, Clean Architecture layers, dependency injection, Firebase wiring, design tokens, a Shell with the three bottom tabs (placeholders), and Firestore security rules and indexes.

## Architecture

    MAUI (UI, ViewModels, composition root)
       |--> Infrastructure (Firebase Auth/Firestore, repositories)  --> Application
       '--> Application (use-case services, DTOs, Result)           --> Domain
    Domain (entities, Period, Money, repository interfaces)   <- depends on nothing

- ViewModels only talk to Application services. Only Infrastructure references Firebase.
- Domain, Application: `net10.0`. Infrastructure and MAUI: `net10.0-android` (+ `net10.0-ios` on macOS).
- Firebase access uses **Plugin.Firebase** (native Android/iOS SDKs): Auth session persistence and Firestore offline cache come built in.

## Key decisions
1. **`Period` value object** (year + month together). A record's `Period` is get-only, so edits can't move it to another month.
2. **Money is stored as integer minor units** (`amountMinor` = amount x 100). Firestore has no decimal type; this avoids floating point drift. The domain uses `decimal`.
3. **Expected expenses** get their own collection: `users/{uid}/expectedExpenses/{id}` (same shape as expenses).
4. **Few reads:** the dashboard loads each year's income, expenses and expected expenses once per collection, then derives monthly totals, yearly totals and chart data in memory.
5. Services return `Result<T>` so ViewModels show errors consistently.
6. Security rules validate shape, amount > 0 and month 1-12, and isolate every user under their own UID.

## Setup
1. Install the .NET 10 SDK and the MAUI workload: `dotnet workload install maui`
2. In the [Firebase console](https://console.firebase.google.com): create a project, enable **Authentication > Email/Password** and **Cloud Firestore**.
3. Pick your IDs and set `<ApplicationId>` in `PersonalFinanceTracker.MAUI.csproj` (default `com.yourname.financetracker`). Use the same value as the Android package name / iOS bundle ID.
4. Register the Android app, download `google-services.json` to `src/PersonalFinanceTracker.MAUI/Platforms/Android/`.
5. Register the iOS app (macOS only), download `GoogleService-Info.plist` to `src/PersonalFinanceTracker.MAUI/Platforms/iOS/`.
6. Deploy rules and indexes: `npm i -g firebase-tools && firebase login && firebase deploy --only firestore`
7. Run: `dotnet build -t:Run -f net10.0-android src/PersonalFinanceTracker.MAUI` (or use Visual Studio / Rider).

Expected result: the app launches with three tabs (Dashboard, Income, Expenses), each showing its placeholder.

## Verified vs not verified
- Domain and Application logic compiled and ran in a scratch harness (period handling, rounding, validation, edit preserves period).
- The MAUI, Infrastructure and Firebase parts need the MAUI workload plus Android/iOS SDKs, so they were NOT built here. If restore or init fails, check the Plugin.Firebase README ("MAUI Project Configuration"): the package versions in `Directory.Build.props` and `Helpers/FirebaseBootstrap.cs` are the likeliest places to adjust.

## Next: Phase 2 (Authentication)
Login page, `FirebaseAuthService`, `CurrentUserProvider`, session-based redirect in `App.xaml.cs`, and the three-dot menu with Sign Out.
