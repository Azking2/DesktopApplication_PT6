# RouteWatch verification record

## Automated checks

Command: `dotnet test RouteWatch.sln --no-restore -m:1 -v:minimal`

Result: **10 passed, 0 failed, 0 skipped**. This includes all eight required cases, the starter's separate non-assessed HTTP-handler example, and a supplemental delayed-refresh MVVM check for MA-01.

| Case | Result | Evidence checked |
|---|---|---|
| TC-01 Valid API response | Pass | Request branch, stored identifiers, branch, locations, status, UTC timestamps; mismatched-branch reply rejected without changing data. |
| TC-02 HTTP failure preservation | Pass | HTTP 500 with an otherwise valid empty body throws and leaves saved values unchanged. |
| TC-03 Invalid JSON recovery | Pass | Invalid JSON reports an invalid-data failure and leaves saved values unchanged. |
| TC-04 Idempotent synchronization | Pass | Repeated refresh creates no duplicates; update changes TRACK-01, adds TRACK-03, retains omitted TRACK-02; empty refresh deletes nothing. |
| TC-05 Branch isolation | Pass | BR-001 and BR-002 TRACK-01 records remain separate; branch reads, filters, and summary totals are isolated. |
| TC-06 Filtering and summaries | Pass | InTransit filter displays only its match while counts cover all branch rows; All restores the full set. |
| TC-07 CSV export | Pass | A CSV parser validates header, values, UTC timestamp, comma, quote, and multiline escaping. |
| TC-08 Persistence between sessions | Pass | A second service and context read records from the same file-backed temporary SQLite database. |
| MA-01 supplemental delayed-refresh check | Pass | With a delayed fake response, IsBusy is set, overlapping refresh is disabled, the status filter can change during the wait, and completion is reported. |

## Build and dependency checks

- `dotnet build RouteWatch.sln --no-restore -m:1`: succeeded with 0 warnings and 0 errors.
- NuGet vulnerability check for all solution projects: no vulnerable packages reported. The Avalonia Linux transitive `Tmds.DBus.Protocol` dependency was raised to its patched compatible 0.21.3 release.
- The solution retains the supplied Avalonia, MVVM, EF Core, SQLite, and xUnit architecture.

## Manual acceptance

**MA-01 Responsive external operations — partially verified.** The supplied HubLink service started on `127.0.0.1:5080` and its BR-001 endpoint returned five shipments. The controlled delay endpoint returned five shipments after 10.2 seconds while the published app process remained alive. The supplemental MVVM test verified that a delayed refresh remains asynchronous, blocks a second refresh, permits changing the filter, and reports completion. The desktop automation bridge was unavailable, so the delay-refresh click and in-window interaction could not be observed directly. UI failure feedback for an unavailable service still needs a manual check using `Student-Setup-and-Verification.md`.

**MA-02 Self-contained Windows x64 release — partially verified.** `dotnet publish -c Release -r win-x64 --self-contained true` succeeded. `publish\win-x64` contains `RouteWatch.Desktop.exe`, an appsettings file, runtime configuration listing an included .NET framework, Avalonia assemblies, and `e_sqlite3.dll`. The executable was launched directly from the publish folder outside Visual Studio and remained running during both the 20-second process check and the 10.2-second HubLink delay. The desktop automation bridge was unavailable, so the visible window and local browsing/export workflows were not manually operated. A final visual/manual check should be completed on the target Windows x64 device.

## Remaining student steps

1. Replace the two pair-name placeholders in `README.md`.
2. Complete the MA-01 and MA-02 visual checks on the desktop and update this record with what you observed.
