# NauTilus Optimizer

**A lightweight app to optimize and speed up your PC**, repair the system and check Windows 11 compatibility. Works on **Windows 10 and Windows 11**.

Developed by **[NauTilus Motion](https://nautilusmotion.com)** · Open source · MIT License

![NauTilus Optimizer](docs/screenshot.png)

---

## Languages

On launch, NauTilus Optimizer asks you to pick a language. Available languages:

**English · Español · Русский · Français · Deutsch · Português**

The whole interface — options, descriptions, the Windows 11 checker and the log — is translated. Adding more languages is trivial: they are plain data tables in [`src/Loc.cs`](src/Loc.cs).

![Language selector](docs/screenshot-languages.png)

## What it does

The app has three tabs: **Optimization**, **Windows 11 compatibility** and **System**.

### 1. Optimization

Applies, in one click, a set of safe, well-known optimizations for PCs of any kind:

| Category | Optimizations |
|----------|---------------|
| **Energy** | High-performance power plan, no sleep while working, USB selective suspend off, hibernation off (frees disk) |
| **Appearance & animations** | Visual effects tuned for best performance, instant menus, no transparency, disable Widgets, declutter Start/taskbar, open Explorer to This PC |
| **Background services** | Telemetry/diagnostics, unnecessary services (Fax, Maps, Xbox, Remote Registry, geolocation…), SysMain/Superfetch and search indexing |
| **Scheduled tasks** | Disables background compatibility, CEIP, disk diagnostics, maps and feedback tasks that consume CPU and disk |
| **Privacy & apps** | Background apps, suggestions/ads, advertising ID, **Windows Copilot**, **Windows Recall** (periodic screen snapshots), tailored experiences, Game Bar, Cortana, P2P downloads (Delivery Optimization) and OneDrive (optional) |
| **System performance** | CPU priority to the active app, faster shutdown, NTFS tweaks, remove the startup delay, reduce the boot menu timeout, ensure TRIM (SSD) |
| **Cleanup** | Clears temp files and the Windows Update cache, and frees reserved storage (optional) |
| **System repair** | `DISM /RestoreHealth` (repairs the Windows image) and `SFC /scannow` (repairs system files) |

Each optimization is an **independent toggle** with a **risk label** (Low / Medium) so you know what you're touching. Quick presets: **Recommended**, **Select all** and **None**.

> Repair tasks (DISM and SFC) and the *(optional)* items are **off by default**, as they can take several minutes or aren't desirable on every machine.

#### Reversible: "Restore Windows defaults"

Almost every optimization can be **undone**. Tick the options you want to revert and press **Restore Windows defaults**: the app returns them to their original Windows state (re-enables services, animations, etc.). Cleanup and repair tasks are not reversible (marked as such).

### 2. Windows 11 compatibility

A built-in checker that analyzes whether the PC meets the **official minimum Windows 11 requirements** and shows, point by point, what passes and what doesn't:

- RAM (≥ 4 GB)
- System disk (≥ 64 GB)
- **TPM 2.0** chip
- **Secure Boot (UEFI)**
- **Compatible processor**: 64-bit, 2+ cores, 1+ GHz **and an adequate generation** — Intel Core 8th gen or newer, AMD Ryzen 2000 or newer. (A 2nd/3rd-gen Intel, even with 4 cores, is correctly flagged as **not compatible**.)

> TPM and Secure Boot checks need administrator rights (which the app already requests). The CPU check is an estimate by generation; Microsoft also keeps its own model list, so edge cases may need manual confirmation.

![Windows 11 checker](docs/screenshot-win11.png)

### 3. System

An overview of the PC's components — processor, graphics, memory, storage (SSD/HDD), operating system and motherboard — with a plain-language verdict of what the machine is best suited for, such as *"Perfect for office work and multitasking"*, *"Ready for gaming and demanding tasks"* or *"Basic PC — best kept light and optimized"*.

![System components](docs/screenshot-system.png)

## Safety and reversibility

- **Restore Windows defaults**: most changes can be undone from within the app (see above).
- Next to the optimize button there's an option to **create a system restore point** before applying changes. It's **off by default**; enable it if you want an extra safety net via Windows *System Protection*.
- Critical services are left untouched: **printers, audio, network and Plug and Play stay intact**.
- Every action is recorded in the **Log** panel during the run.

> **Restart when finished.** If you don't restart, some changes may not be applied.

## Requirements

- Windows 10 or Windows 11 (also runs on 7/8.1).
- .NET Framework 4.x — **already included in Windows 10 and 11**, nothing to install.
- Administrator rights (the app requests them automatically via UAC).

## Install & use

1. Copy `NautilusOptimizer.exe` to the PC (no installation needed).
2. Double-click it. Accept the User Account Control (UAC) prompt.
3. Pick your language, review the optimizations (optionally enable *Create a restore point*) and press **Optimize now**.
4. **Restart the PC** when it finishes so all changes take effect.

The executable is a single file (~240 KB) with no external dependencies.

## Build from source

You don't need Visual Studio or the .NET SDK: it uses the C# compiler (`csc.exe`) already shipped with Windows.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

The executable is produced in `dist\NautilusOptimizer.exe`.

## Project structure

```
NautilusOptimizer/
├─ src/
│  ├─ Program.cs         Entry point and language startup gate
│  ├─ LanguageWindow.cs  Language selection screen
│  ├─ MainWindow.cs      Main UI (WPF built in code, no XAML)
│  ├─ Engine.cs          Optimization catalog, engine and Windows 11 checker
│  ├─ Loc.cs             Translations (6 languages)
│  ├─ ToggleSwitch.cs    Custom brand toggle
│  └─ Theme.cs           Palette and styles (NauTilus Motion look)
├─ tools/IconGen.cs      Reproducible app-icon generator
├─ build/
│  ├─ app.manifest       UAC manifest + Win10/11 compatibility + DPI
│  └─ appicon.ico/.png   App icon
├─ build.ps1             Build script (no SDK required)
├─ docs/                 Screenshots
├─ LICENSE               MIT License
└─ README.md
```

## Tech

- **C# + WPF** on .NET Framework 4.x (preinstalled on Windows).
- UI built entirely in code, no XAML, for a tiny standalone executable.
- No telemetry, no internet connections, no third-party libraries.

## License

Distributed under the **MIT License**. You are free to use, modify and redistribute the software with attribution. See [LICENSE](LICENSE).

---

<p align="center">Made with care by <strong>NauTilus Motion</strong> · <a href="https://nautilusmotion.com">nautilusmotion.com</a></p>
