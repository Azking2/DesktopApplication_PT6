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
| MA-01 supplemental delayed-refresh check | Pass | A delayed fake response keeps IsBusy set, blocks overlapping refresh, permits filter changes, and reports completion. |

## Build and dependency checks

- `dotnet build RouteWatch.sln --no-restore -m:1`: succeeded with 0 warnings and 0 errors.
- NuGet vulnerability check for all solution projects: no vulnerable packages reported. The Avalonia Linux transitive `Tmds.DBus.Protocol` dependency was raised to its patched compatible 0.21.3 release.
- The solution retains the supplied Avalonia, MVVM, EF Core, SQLite, and xUnit architecture.

## Manual acceptance

### MA-01 Responsive external operations — partially verified

The HubLink service ran at `http://127.0.0.1:5080` and the app used branch `BR-001`. The delay-in-progress capture shows the app displaying its 10-second delay message; the completion capture shows success with five shipments. The failed-request capture shows the connection error for port 5999 while previously saved shipment rows remain visible. These captures verify request feedback and data retention. **The screenshots do not show a status-filter change while the delayed request is still running, so UI responsiveness during the wait still needs that interaction check.**

![MA-01 delay request in progress](verification-evidence/MA-01-delay-in-progress.png)

![MA-01 delay request completed with five shipments](verification-evidence/MA-01-delay-complete.png)

![MA-01 failed request with saved shipments retained](verification-evidence/MA-01-request-failure.png)

### MA-02 Self-contained Windows x64 release — verified

The release-folder capture shows `RouteWatch.Desktop.exe`, its runtime configuration, and bundled dependencies. The app capture shows RouteWatch running outside Visual Studio with five saved BR-001 shipments and summary counts. The saved-record workflow was therefore exercised. The CSV save-dialog capture is included; the resulting `routewatch-shipments.csv` was subsequently found in the publish folder and inspected. It contains the CSV header and five shipment rows, including escaped comma and quote fields. The export screenshot was taken at the save dialog, before its completion message appeared.

![MA-02 published release files](verification-evidence/MA-02-release-files.png)

![MA-02 app running with locally saved records](verification-evidence/MA-02-app-running.png)

![MA-02 CSV export save dialog](verification-evidence/MA-02-csv-export.png)

## Remaining steps

1. Repeat the MA-01 delay check and change the status filter before the request completes; capture the changed filter while the app is still waiting.
2. Replace the two pair-name placeholders in the root `README.md` if required for submission.
