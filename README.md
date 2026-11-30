# RouteWatch — Desktop Application Development Performance Task 6

RouteWatch is a Windows desktop app for retrieving shipment data by branch, saving a local SQLite copy, filtering and summarizing shipments, and exporting displayed rows to CSV.

## Project files

- `RouteWatch-Starter/` — application source, solution, xUnit tests, and self-contained Windows x64 release under `publish/win-x64/`.
- `Verification-Record.md` — build, test, and manual-check results.

## Pair members

- Student 1: John Paul A. Cañarejo
- Student 2: James A. Dales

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

## Run the app

From `RouteWatch-Starter`, run:

```powershell
dotnet run --project .\RouteWatch.Desktop\RouteWatch.Desktop.csproj
```

The app reads `RouteWatch.Desktop\appsettings.json` beside its executable. The API address and starting branch can also be changed in the app for the current session. Local records are stored at `%LOCALAPPDATA%\RouteWatch-Student\shipments.db`.

The self-contained release is in `RouteWatch-Starter\publish\win-x64`. Run `RouteWatch.Desktop.exe` from that folder and keep its files together.

## Verification

The recorded automated result is **10 passed, 0 failed, 0 skipped**. See `Verification-Record.md` for automated results and manual acceptance outcomes.

## Acknowledgement

AI assistance was used to review the task requirements, repair the application, implement tests, and prepare verification notes. Both students should review the changes and be ready to explain the synchronization and test cases.

