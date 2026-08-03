# StarRupture Dedicated Server

[![WindowsGSH](.github/assets/windowsgsh-badge.svg)](https://windowsgsh.com)
[![Status](https://img.shields.io/badge/status-needs_live_test-F59E0B)](#status)
[![Module version](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fraw.githubusercontent.com%2FWindowsGSH%2FWindowsGSH.StarRupture%2Fmain%2FStarRupture.mod%2Fmodule.json&query=%24.version&prefix=v&label=module&color=F0B323)](StarRupture.mod/module.json)
[![Requires WindowsGSH](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fraw.githubusercontent.com%2FWindowsGSH%2FWindowsGSH.StarRupture%2Fmain%2FStarRupture.mod%2Fmodule.json%3Fbadge%3Dminimum&query=%24.minimumWindowsGshVersion&prefix=v&label=requires%20WindowsGSH&color=2563EB)](StarRupture.mod/module.json)
[![Licence](https://img.shields.io/badge/licence-MIT-64748B)](LICENSE.md)

This module installs, launches, monitors, and backs up the vendor's experimental StarRupture dedicated server.

## Status

**NEEDS LIVE TEST.** Current Steam identity, executable, and launch arguments pass static host validation. The vendor currently labels this dedicated server experimental, and end-to-end behavior requires a current live server.

## Installation

WindowsGSH installs anonymous SteamCMD app `3809400` and launches `StarRuptureServerEOS.exe` directly. The `EOS` suffix reflects the game's use of Epic Online Services for networking.

## Configuration

WindowsGSH launches the server with `-Log -Port=<Game Port>` on every start. There is no separate configuration file managed by this module; `DSSettings.txt` at the install root is vendor-owned and untouched.

## Networking

| Purpose | Default | Protocol | Exposure |
| --- | ---: | --- | --- |
| Game traffic | `7777` | UDP | Public; firewall/UPnP eligible |

## Query, console, and administration

WindowsGSH reports supervised process state. RCON and remote administration are not advertised until implemented and verified.

## Files and backups

- Executable: `StarRuptureServerEOS.exe`
- Logs: `StarRupture/Saved/Logs`
- Backup targets: `StarRupture/Saved` directory (optional) and the root `DSSettings.txt` file (optional)

## Known limitations

- The vendor labels this dedicated server experimental; executable, argument, and save-path behavior can change without notice.
- RCON is not implemented.
- Only a game port is configurable; there is no exposed query or admin port.

## Beta verification checklist

- [ ] Fresh-install/update app `3809400` and verify `StarRuptureServerEOS.exe`.
- [ ] Confirm the configured port argument applies.
- [ ] Start, attach, restart WindowsGSH, stop, and confirm `StarRupture/Saved` and `DSSettings.txt` integrity.
- [ ] Verify direct connection and player join on UDP `7777`.
- [ ] Test direct and WindowsGSM `serverfiles` imports using Copy and Adopt.
- [ ] Back up and restore `StarRupture/Saved` and `DSSettings.txt`.

## Support

Report issues through the [issue tracker](https://github.com/WindowsGSH/WindowsGSH.StarRupture/issues) with sanitized version and log details. Never post credentials or private world data.

## Support development

If you like the work I do and would like to support continued WindowsGSH and module development, you can contribute here:

- [Ko-fi](https://ko-fi.com/shenniko)
- [PayPal](https://paypal.me/shenniko)

## Trust and source

Modules execute with WindowsGSH's Windows permissions. Review [`StarRuptureModule.cs`](StarRupture.mod/StarRuptureModule.cs), [`module.json`](StarRupture.mod/module.json), and [SECURITY.md](SECURITY.md) before installing. Obtain StarRupture server files only through the official Steam app `3809400`.
