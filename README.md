# RouteWatch — Desktop Application Development Performance Task 6

RouteWatch is a Windows desktop app for retrieving shipment data by branch, saving a local SQLite copy, filtering and summarizing shipments, and exporting displayed rows to CSV.

## Project files

- `RouteWatch-Starter/` — application source, solution, xUnit tests, and self-contained Windows x64 release under `publish/win-x64/`.
- `Performance-Task-6-Student-Handout.md`, `RouteWatch-Test-Case-Suite.md`, `Student-Setup-and-Verification.md`, and `HubLink-Student-API-Reference.md` — task references.
- `Verification-Record.md` — build, test, and manual-check results.

## Pair members

- Student 1: [Enter name]
- Student 2: [Enter name]

## Requirements

- .NET 10 SDK to build and test.
- Windows x64 to run the supplied release.

## Build and test

Open PowerShell in `RouteWatch-Starter` and run:

```powershell
dotnet restore .\RouteWatch.sln
dotnet build .\RouteWatch.sln
dotnet test .\RouteWatch.sln
```

The assessed xUnit tests use fake HTTP responses, JSON fixtures, and temporary SQLite databases. They do not require the HubLink server.

## Run the app

From `RouteWatch-Starter`, run:

```powershell
dotnet run --project .\RouteWatch.Desktop\RouteWatch.Desktop.csproj
```

The app reads `RouteWatch.Desktop\appsettings.json` beside its executable. The API address and starting branch can also be changed in the app for the current session. Local records are stored at `%LOCALAPPDATA%\RouteWatch-Student\shipments.db`.

The self-contained release is in `RouteWatch-Starter\publish\win-x64`. Run `RouteWatch.Desktop.exe` from that folder and keep its files together.

## HubLink service

The instructor-provided HubLink test service is separate and is not included here. Follow `Student-Setup-and-Verification.md` to start it and complete the manual checks.

## Verification

The recorded automated result is **10 passed, 0 failed, 0 skipped**. The verification record describes manual desktop checks that still need student confirmation and the two pair-name placeholders to fill in.

## Acknowledgement

AI assistance was used to review the task requirements, repair the application, implement tests, and prepare verification notes. Both students should review the changes and be ready to explain the synchronization and test cases.
