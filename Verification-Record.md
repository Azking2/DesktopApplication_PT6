# RouteWatch verification record

## Automated verification

Command: `dotnet test RouteWatch.sln --no-restore -m:1 -v:minimal`

Result: **10 passed, 0 failed, 0 skipped**. The run covered all eight required cases, the starter HTTP-handler example, and a supplemental delayed-refresh MVVM check.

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

The HubLink service was run at `http://127.0.0.1:5080` with branch `BR-001`. The published app was exercised with the 10-second delay option. The app remained usable during the wait, completed successfully, and displayed five received shipments. An unavailable service at port `5999` produced a connection failure message while the previously saved shipment rows remained available.

### MA-02 — Self-Contained Windows x64 Release: Verified

The published `RouteWatch.Desktop.exe` was launched from `publish/win-x64` outside Visual Studio. The release folder contained its app configuration, runtime files, and bundled dependencies. The app loaded five saved `BR-001` shipments and displayed their summary counts. CSV export completed; the resulting file contained the expected header and five shipment rows, including correctly escaped comma and quote values.

## Release result

The solution builds without compilation errors, all automated tests pass, both manual acceptance scenarios were completed, and the self-contained Windows x64 release launched and supported the checked local workflows.
