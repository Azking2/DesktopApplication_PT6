# RouteWatch verification record

## Automated verification

Command: `dotnet test RouteWatch.sln --no-restore -m:1 -v:minimal`

Result: **10 passed, 0 failed, 0 skipped**. This includes all eight required cases, the starter HTTP-handler example, and a supplemental delayed-refresh MVVM check.

| Case | Result | Verification |
|---|---|---|
| TC-01 Valid API response | Pass | Valid records were parsed and saved; mismatched-branch data was rejected without changing stored data. |
| TC-02 HTTP failure preservation | Pass | An HTTP 500 response left saved values unchanged. |
| TC-03 Invalid JSON recovery | Pass | Invalid JSON was reported as invalid data and left saved values unchanged. |
| TC-04 Idempotent synchronization | Pass | Repeated refreshes created no duplicates; updates were applied, omitted rows were retained, and an empty response deleted nothing. |
| TC-05 Branch isolation | Pass | Matching tracking numbers from different branches remained separate; branch reads, filters, and summaries were isolated. |
| TC-06 Filtering and summaries | Pass | Status filters changed displayed rows while summary counts covered all rows for the branch. |
| TC-07 CSV export | Pass | CSV header, values, timestamps, commas, quotes, and multiline escaping were validated. |
| TC-08 Persistence between sessions | Pass | A second service and context read records from the same file-backed SQLite database. |
| MA-01 delayed-refresh MVVM check | Pass | A delayed response kept the operation busy, prevented overlapping refreshes, allowed filter changes, and reported completion. |

## Build and dependencies

- `dotnet build RouteWatch.sln --no-restore -m:1` succeeded with 0 warnings and 0 errors.
- NuGet vulnerability checks reported no vulnerable packages. The compatible patched `Tmds.DBus.Protocol` 0.21.3 release is used.

## Manual acceptance

### MA-01 — Responsive External Operations: Verified

The HubLink service ran at `http://127.0.0.1:5080` with branch `BR-001`. During the 10-second delayed request, the app remained usable for a status-filter change and then reported success with five shipments. A request to the unavailable service at port `5999` displayed a connection failure while preserving previously saved shipments.

![MA-01 delayed request in progress](verification-images/MA-01-delay-in-progress.png)

![MA-01 delayed request completed with five shipments](verification-images/MA-01-delay-complete.png)

![MA-01 failed request with saved shipments retained](verification-images/MA-01-request-failure.png)

### MA-02 — Self-Contained Windows x64 Release: Verified

The published `RouteWatch.Desktop.exe` was launched from `publish/win-x64` outside Visual Studio. The release folder contained its app configuration, runtime files, and bundled dependencies. The app loaded five saved `BR-001` shipments and displayed their summary counts. CSV export completed; the resulting file contained the expected header and five shipment rows, including correctly escaped comma and quote values.

![MA-02 published release files](verification-images/MA-02-release-files.png)

![MA-02 app running with locally saved records](verification-images/MA-02-app-running.png)

![MA-02 CSV export](verification-images/MA-02-csv-export.png)

## Release result

The solution builds without compilation errors, all automated tests pass, both manual acceptance scenarios were completed, and the self-contained Windows x64 release launched and supported the checked local workflows.
