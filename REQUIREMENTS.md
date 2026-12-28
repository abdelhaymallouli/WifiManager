# WifiManager — MVP acceptance record

The ten tickets are implemented for Windows desktop. Live connection acceptance is pending. The Release run passed 48 cases using dotnet test WifiManager.tests -c Release --no-restore. Discovery tests use Windows. Connection and disconnection tests use simulated operations.

| Ticket | Acceptance criteria | Verification |
| --- | --- | --- |
| WIFI-001 | Start empty, scan on launch, show original names and a hidden-network label. Remove exact name/security duplicates. Distinguish no results from scan errors. Show progress while scanning. | Automated discovery, UI and simulated failure cases. Check live disabled radio and privacy restrictions. |
| WIFI-002 | Show current signal quality as a percentage. Omit missing readings. | Model, Windows and UI tests |
| WIFI-003 | Show Open, Secured or Unknown. Keep same-name networks separate when their security differs. | Model, Windows and UI tests |
| WIFI-004 | Refresh once per request, ignore overlap, preserve previous results until completion and permit retry after failure. | See [refresh checklist](WIFI-004.md). |
| WIFI-005 | Select one network, keep selection across signal changes and clear it when no matching network remains. | ViewModel and WPF tests |
| WIFI-006 | Mask password entry, reject empty required credentials, clear input when canceling or changing selection. Skip credentials for open or saved profiles. | WPF, validation and profile tests |
| WIFI-007 | Request a connection to the selected adapter and network. Do not accept a different network as success. | Simulated completion and wrong-network checks. Live test pending. |
| WIFI-008 | Display current state at launch, during operations and after Windows reports changes. | Simulated state checks. Verify the three-second status monitor on Windows. |
| WIFI-009 | Explain failures, preserve actual connection state and permit retry. Windows supplies the failure reason when available. | Simulated timeout and retry checks. Live credential rejection pending. |
| WIFI-010 | Enable disconnect only for an active connection and verify state afterward. | Simulated success and failure. Live test pending. |

## Implementation decisions

The ViewModel receives a scanner and connection service. The Windows service handles device access. The window owns password input and clears it on submission. Passwords are passed in memory to Windows and never intentionally logged or written to project files. Managed strings may remain in memory until garbage collection.

Existing Windows profiles are reused. New connections use temporary profiles for open infrastructure networks and WPA2-Personal or WPA3-Personal with AES-CCMP. New personal passphrases accept 8–63 characters, plus 64 hexadecimal digits for WPA2. Configure enterprise, unsupported or unnamed hidden networks in Windows first. The app does not install new saved profiles. An open network may still require a browser sign-in.

The display groups by exact network name and security category. On computers with multiple wireless adapters the app shows one active connection, preferring the most recently targeted adapter. Status indicates Wi-Fi association, not internet reachability.

## Manual acceptance on a test laptop

Use a network you control. Joining another network or disconnecting may interrupt an existing session.

- [ ] Launch the Release build. Compare the active name with Windows, refresh and resize during scanning.
- [ ] Verify disabled Wi-Fi, missing adapter and denied permission messages where reproducible.
- [ ] Select an open network and confirm no password prompt. Select a new personal network, check masking, then cancel.
- [ ] Join a test hotspot. Confirm the active network in Windows, then verify disconnect and reconnect.
- [ ] Check rejected credentials and an unavailable hotspot. Verify the actual state remains visible and retry succeeds.
- [ ] Change networks in Windows and verify the display updates. Recheck previous networks and saved profiles.

## Development notes

The new domain and WPF tests were started before their implementations. Additional adapter and profile tests were added after implementation. Keep live network changes separate from automated tests.
