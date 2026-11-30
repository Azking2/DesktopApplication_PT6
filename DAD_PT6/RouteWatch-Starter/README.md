# RouteWatch

RouteWatch is an Avalonia desktop app for retrieving shipment data by branch, keeping a local SQLite copy, filtering and summarizing shipments, and exporting the displayed rows to CSV.

## Pair members

- Student 1: [Enter name]
- Student 2: [Enter name]

## Requirements

- .NET 10 SDK
- Windows x64 for the supplied self-contained release

## Build and test

From this folder, run:

```powershell
dotnet restore .\RouteWatch.sln
dotnet build .\RouteWatch.sln
dotnet test .\RouteWatch.sln
```

The eight assessed xUnit tests use fake HTTP responses, the provided JSON fixtures, and isolated temporary SQLite databases. They do not require HubLink or a live service.

## Run and configure

```powershell
dotnet run --project .\RouteWatch.Desktop\RouteWatch.Desktop.csproj
```

The app reads `RouteWatch.Desktop\appsettings.json` beside its executable. `ApiBaseAddress` is the service base URL and `DefaultBranch` is the starting branch. Both values can also be changed in the app for the current session. The default local service URL is `http://127.0.0.1:5080` and the default branch is `BR-001`.

The app stores local records at `%LOCALAPPDATA%\RouteWatch-Student\shipments.db`. Choose **Load saved** to browse local data without contacting the service. **Refresh from service** retrieves the selected branch and synchronizes records without deleting previously saved shipments. Failed HTTP responses, invalid JSON, invalid branch data, and duplicates are rejected before the stored information changes.

## Local HubLink service and manual check

The instructor provides the optional HubLink test service separately; it is not part of the RouteWatch application. From the course task package, start `HubLink-Local-Server\Start-HubLink.cmd`, then use `http://127.0.0.1:5080` and a branch such as `BR-001` in RouteWatch. Use `Start-HubLink-5081.cmd` if port 5080 is already occupied. The **Use delay test (MA-01)** checkbox targets the controlled delay endpoint; clear it to return to normal refreshes. The automated xUnit suite uses fake responses and does not need the service.

## Publish a self-contained Windows x64 app

From this folder, run:

```powershell
dotnet publish .\RouteWatch.Desktop\RouteWatch.Desktop.csproj `
  -c Release -r win-x64 --self-contained true `
  -o .\publish\win-x64
```

The complete release is in `publish\win-x64`. Run `RouteWatch.Desktop.exe` from that folder; keep the whole folder together. It includes the .NET runtime, `appsettings.json`, Avalonia files, and SQLite native library.

## Acknowledgement

AI assistance was used to review the task requirements, repair the existing application, implement tests, and prepare the verification notes. Both students should review the changes and be ready to explain the synchronization and test cases.
