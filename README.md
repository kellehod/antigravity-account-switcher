# Antigravity Account Switcher

[![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?logo=windows)](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

A small, open-source Windows utility for adding multiple Antigravity accounts
once and switching between them without repeated manual sign-out and sign-in.

This edition has a light account manager and a matching quick-switch panel in the Windows notification area.

## Highlights

- Simplified Chinese, Arabic, and English, with automatic Windows-language detection.
- Pick a saved account directly from the notification area after initial setup. Use the arrow keys to move through the panel or Esc to close it.
- Shared local project and conversation files across profiles.
- Credentials remain protected by Windows for the current user and computer.
- Portable executable with optional local installation and desktop shortcuts.
- The switcher stays in the notification area until you choose **Quit switcher**.

## Download

Build the tray edition below. The [upstream releases](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases) contain the original edition.

## First use

1. Run `AntigravityAccountSwitcher.exe`.
2. Select **Add account** and choose a short profile name.
3. Complete sign-in inside Antigravity.
4. Return to the switcher after the correct email appears and select **OK**.
5. Click the switcher icon in the notification area and pick an account.
   If Antigravity is running, save your work and confirm the restart.

Closing the manager keeps the switcher in the tray. The tray panel opens the
manager or quits the switcher, and dismisses when you click outside it. To launch
straight into the tray, pass `--tray`. Select **⋯ → Language** to change the display language.
Existing saved accounts and their shortcuts also work in the tray edition.

## Privacy and safety

- The utility stores no plaintext credential export.
- Windows protects credentials for the current user and computer.
- Saved credentials do not travel with the executable or a flash drive.
- The utility does not delete local project or conversation files.
- Each user must add their own accounts once on each computer.

Review [SECURITY.md](SECURITY.md) before reporting a security concern.

## Build from source

```powershell
.\build.ps1
```

The build script uses the Windows C# compiler included with the .NET Framework
and creates the executable in the `dist` directory.

## Verify a release

```powershell
Get-FileHash .\AntigravityAccountSwitcher-Portable-v1.1.1.zip -Algorithm SHA256
```

## Contributing

Bug reports and focused pull requests are welcome. See
[CONTRIBUTING.md](CONTRIBUTING.md).

## Disclaimer

This is an independent community utility. It is not affiliated with, endorsed
by, or supported by Google.

## License

Released under the [MIT License](LICENSE).
