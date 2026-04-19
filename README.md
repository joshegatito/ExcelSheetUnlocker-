# Excel Unlocker

A lightweight Windows desktop application to remove sheet, workbook, and VBA protection from Excel files — no password required.

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![Framework](https://img.shields.io/badge/.NET-4.7.2-purple)
![Version](https://img.shields.io/badge/version-1.1.0-green)
![License](https://img.shields.io/badge/license-MIT-orange)

---

## Screenshots

> Coming soon

---

## Features

- Remove **sheet protection** from all worksheets at once
- Remove **workbook protection**
- Unlock **VBA project** password *(macro-enabled files only)*
- Process **multiple files** at the same time
- **Drag & Drop** files directly into the window
- Option to **overwrite** the original file or save as `unlocked_filename.xlsx`
- Real-time **progress bar** per file
- **English / Spanish** interface — easily extensible to more languages
- Delete files from the list with the **Delete key**
- No installation needed — **single portable `.exe`**
- All icons embedded inside the executable

---

## Supported Formats

| Format | Sheet Protection | Workbook Protection | VBA Unlock |
|--------|-----------------|---------------------|------------|
| `.xlsx` | ✅ | ✅ | ❌ N/A |
| `.xlsm` | ✅ | ✅ | ✅ |
| `.xlam` | ✅ | ✅ | ✅ |

---

## Requirements

| | |
|---|---|
| OS | Windows 10 / 11 (64-bit) |
| .NET | Framework 4.7.2 *(pre-installed on Windows 10 v1803+)* |
| Install | None — just run the `.exe` |

---

## How It Works

Excel files (`.xlsx`, `.xlsm`, `.xlam`) are ZIP archives containing XML files internally. Sheet and workbook protection is stored as a simple XML tag:

```xml
<sheetProtection password="..." .../>
<workbookProtection .../>
```

Excel Unlocker extracts the ZIP, removes those tags, and repackages the file — no password needed.

For VBA projects, the tool patches the `vbaProject.bin` binary file to bypass the lock.

---

## Limitations

> ⚠️ **This tool cannot unlock encrypted files.**

If Excel asks for a password **just to open** the file, that file is encrypted with AES-256 — the entire ZIP content is unreadable without the key. This is fundamentally different from sheet/workbook protection.

[Learn more about Excel file encryption → Microsoft Support](https://support.microsoft.com/en-us/office/protect-an-excel-file-7359d4ae-7213-4ac2-b058-f75e9311b599)

---

## Build from Source

### Requirements
- Visual Studio 2019 or later
- .NET Framework 4.7.2 SDK

### Steps

```bash
git clone https://github.com/joshegatito/ExcelSheetUnlocker.git
cd ExcelSheetUnlocker
build.bat
```

The compiled executable will be at `bin\Release\ExcelUnlocker.exe`.

---

## Project Structure

```
ExcelUnlocker/
├── MainForm.cs          # UI — WinForms toolbar + ListView
├── Unlocker.cs          # Core unlock logic
├── Lang.cs              # EN/ES localization
├── Program.cs           # Entry point
├── AssemblyInfo.cs      # Version and developer metadata
├── ExcelUnlocker.csproj # MSBuild project file
├── build.bat            # Build script
└── resource/            # Embedded icons (PNG + ICO)
```

---

## Disclaimer

This tool is intended for **legitimate and ethical use only**, such as:
- Recovering access to your own files when you have forgotten the password
- Managing files within your organization with proper authorization

Bypassing protection on files you do not own or without explicit permission may violate applicable laws or terms of service.

---

## Developer

**Jose Galvan**  
© 2026 Jose Galvan  
Version 1.1.0
