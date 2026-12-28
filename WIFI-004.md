# WIFI-004 — Refresh available Wi-Fi networks

As a user, I want to refresh nearby networks without restarting WifiManager.

## Acceptance checklist

- [x] 4.1 A — A successful scan replaces previous results. Missing networks disappear and names, signal strength and security reflect the new scan. Empty results show “No networks found”.
- [x] 4.1 B — While a scan is pending, additional refresh requests are ignored.
- [x] 4.1 C — Refresh clears the previous message and keeps existing networks visible while waiting. A failed scan clears the list, shows an error and permits a retry.
- [x] 4.2 — Refresh is available when idle. Clicking it requests one new scan. The button is disabled and progress is visible while scanning, including on startup. Completion or failure restores the button.
- [x] 4.3 — Windows scanner tests passed for network names, signal strength and security.
- [ ] Check by hand — On the laptop, open the app, change the available networks using a hotspot, then click Refresh. Confirm that results change without restarting. Move the window during scanning to check responsiveness. Turn off the hotspot and refresh again to verify removal.

## Developer notes

The WPF button invokes AsyncRelayCommand. MainWindowViewModel supplies RefreshNetworksAsync and reports availability through IsScanning. CanExecuteChanged tells WPF to recheck the button when scanning starts or stops. The guard also protects direct calls on the UI thread.

Verification used dotnet test WifiManager.tests --no-restore. All 34 cases passed. Button tests use a controlled scanner so they can pause or fail a scan. The separate hardware tests do not prove that the window stays responsive under real laptop conditions.
