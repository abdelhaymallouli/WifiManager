# WifiManager requirements

**Current ticket — WIFI-001, in progress.** Next, connect the scanner to the laptop's Wi-Fi adapter. Discovery failures belong to WIFI-001. WIFI-009 covers failures when joining a selected network.

## Backlog

| Ticket | User story | Status |
|---|---|---|
| WIFI-001 | Display available Wi-Fi networks | In progress |
| WIFI-002 | Display signal strength | Backlog |
| WIFI-003 | Identify secured and open networks | Backlog |
| WIFI-004 | Refresh available networks | Backlog |
| WIFI-005 | Select a Wi-Fi network | Backlog |
| WIFI-006 | Enter a password when required | Backlog |
| WIFI-007 | Connect to the selected network | Backlog |
| WIFI-008 | Display connection status | Backlog |
| WIFI-009 | Handle connection failures | Backlog |
| WIFI-010 | Disconnect from the current network | Backlog |

## WIFI-001 — Display available Wi-Fi networks

As a user, I want to see available Wi-Fi networks so I can choose one.

### Acceptance scenarios

| # | Expected behavior | Verified in unit tests | Remaining work |
|---|---|---|---|
| 1 | The Wi-Fi list starts empty. | The ViewModel starts with an empty list. | Confirm the initial window state. |
| 2 | Scanning starts automatically when the app opens. | Calling `InitializeAsync()` requests a scan. | Call it when the window opens and verify a real scan starts. |
| 3 | Display all discovered networks with their original names. | Single and multiple simulated names are preserved. | Retrieve real names and display them in WPF. |
| 4 | Avoid duplicate networks. | Identical names appear once per scan. | Check the displayed list on Windows. |
| 5 | Display hidden networks as “Hidden Network”. | An empty name receives this label. | Verify how Windows reports hidden networks and check the label. |
| 6 | Display “No networks found” after a successful empty scan. | The list stays empty and the status message is set. | Show the message in the window. |
| 7 | Show a loading indicator while scanning. | `IsScanning` is true during a pending scan and false before scanning and after success or failure. | Bind the indicator and verify its visibility. |
| 8 | Keep the application responsive during scanning. | A simulated scan can remain pending. | Verify the window can move and repaint during a real scan. |
| 9 | Display an appropriate error when scanning fails. | Generic failure handling is tested. | Verify each case below. |

### Scenario 9 — Scan failures

| Cause | Current coverage | Acceptance check |
|---|---|---|
| Missing Wi-Fi adapter | Pending | Explain that no adapter is available. |
| Disabled Wi-Fi | Pending | Explain that Wi-Fi is disabled. |
| Permission denied | Pending | Explain that permission is required. |
| Unexpected error | ViewModel tested | Show “Unable to scan for networks”. |

For each failure, check that the loading indicator disappears and the window remains usable.

### Implementation and test evidence

The [ViewModel](WifiManager/ViewModels/WifiManagerViewModel.cs) uses [IWifiScanner](WifiManager/Services/IWifiScanner.cs). The [unit tests](WifiManager.tests/WifiManagerViewModelTests.cs) use [SpyWifiScanner](WifiManager.tests/TestDoubles/SpyWifiScanner.cs) to simulate successful, delayed and failed scans. The current duplicate rule compares names only, with exact capitalization.

Run `dotnet test WifiManager.tests --no-restore` after restoring dependencies. Latest local run after the error-handling refactor passed all 13 cases, including the list title test. No real adapter or WPF window was exercised.

### Remaining work before closing WIFI-001

- [ ] Implement a Windows scanner and verify discovery on the laptop.
- [ ] Distinguish missing hardware, disabled Wi-Fi and denied permission. Add tests for each case.
- [ ] Connect [MainWindow](WifiManager/MainWindow.xaml) to the ViewModel, start scanning on open and display results, progress and messages.
- [ ] Run the acceptance scenarios in the application and record the results here before closing the ticket.
