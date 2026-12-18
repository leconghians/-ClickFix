# ClickFix

ClickFix is a portable Windows utility that filters accidental double-clicks from a bouncing left mouse button. It runs offline and requires no installation.

## Quick start

1. Exit MouseFix, MouseFix40 or MouseFix100 if running. Open `ClickFix.exe` on Windows 10 or 11 with .NET Framework 4.8. If ClickFix has no saved setting, it uses your previous MouseFix setting when available.
2. Click **Test clicks** slowly 20 times. Compare the registered count with your physical clicks, then try a deliberate double-click in File Explorer.
3. Start at **100 ms**. If ClickFix blocks intentional double-clicks, lower the debounce time in 5 ms steps. If accidental clicks still get through, raise it slightly. You can enter any value from 10 to 250 ms and press Enter.
4. Minimize the window to keep filtering in the background. Right-click the system tray icon to reopen ClickFix or exit. Closing the window exits the app. ClickFix does not start automatically at sign-in.

## How it works

ClickFix uses the Windows `WH_MOUSE_LL` hook in your session. It blocks a left-button press and its matching release when both conditions hold.

- The press occurs less than the configured time after the previous accepted release.
- The pointer has moved no more than four pixels along either axis since that release.

ClickFix ignores injected events. All connected mice share the same filter. A fast intentional press, including the start of a drag, may be blocked. Select **Pause** when you need rapid clicks. ClickFix cannot repair a worn switch or prevent a premature release during a drag. Games using Raw Input may bypass the filter.

## Privacy and removal

ClickFix saves only the debounce time in `%LOCALAPPDATA%\ClickFix\delay.txt`. It keeps the coordinates and timing needed for comparison in memory. It does not log click history or send data over the network. To remove ClickFix, exit the app and delete the executable and, optionally, the settings file.

## Build and test

Run these commands in PowerShell from the repository root on Windows with .NET Framework 4.8.

```powershell
.\build.cmd
.\bin\ClickFix.exe
```

The build script uses the .NET Framework C# compiler and runs the filter tests in `Tests.cs` before building the executable. No NuGet packages are required. GitHub Actions runs the tests and uploads the executable on each push and pull request.

Before releasing, check single clicks, double-clicks, dragging, pausing and restoring from the tray. Restart the app to verify that the debounce time persists. The default build is unsigned.
