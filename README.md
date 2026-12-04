<div align="center">

<img src="QCU_SDOTS/Resources/qcu_logo.png" alt="QCU Logo" width="120" />

# QCU SDOTS

### Student Disciplinary Offense Tracking System

*Log offenses. Track sanctions. Issue clearances. All in one desktop app.*

![VB.NET](https://img.shields.io/badge/VB.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.8-1D3F9E?style=for-the-badge)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![Windows](https://img.shields.io/badge/Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white)

[Features](#-features) • [Quick Start](#-quick-start) • [Database](#-database) • [Structure](#-project-structure)

</div>

---

## Features

| | Module | What it does |
|---|---|---|
| **Login** | Secure sign-in with optional "Remember me" |
| **Dashboard** | Live counts of offenses and sanctions, plus recent records |
| **Log Offense** | Minor/Major categories, warning levels, sanctions, up to 3 proof files |
| **Auto-Escalation** | A student's 3rd minor offense becomes a major offense automatically |
| **Sanction Tracker** | Update status, community service hours, and officer remarks |
| **Search Records** | Filter by student, department, offense, or status |
| **Clearance Generator** | Check eligibility and preview the clearance certificate |
| **CSV Export** | Export all active disciplinary records |
| **Log Out** | One click from the sidebar back to the login screen |

---

## Quick Start

**Requirements**

- Windows 10 or later
- Visual Studio 2022+ with the **.NET desktop development** workload
- Internet for the first NuGet restore

**Steps**

```bash
git clone https://github.com/justren-asp/QCU_SDOTS.git
```

1. Open `QCU_SDOTS.slnx` in Visual Studio
2. Right-click the solution → **Restore NuGet Packages**
3. **Build → Rebuild Solution**, then press **F5**

> [!WARNING]
> **Downloaded as a ZIP?** Windows blocks the files and the build fails on `Resources.resx`.
> Right-click the ZIP → **Properties** → tick **Unblock** → extract again,
> or run `Get-ChildItem <folder> -Recurse | Unblock-File` in PowerShell.

### Default Login

| Username | Password |
|:--------:|:--------:|
| `admin` | `admin123` |

> [!CAUTION]
> This account is created automatically on first run while the users table is empty. Change it before real use.

---

## Database

No database server needed. SQLite is created automatically on first launch:

```
%LocalAppData%\QCU_SDOTS\qcu_sdots.sqlite3
```

- Schema and starter data (departments, offenses, warnings, sanctions, sample students) live in `QCU_SDOTS/db/001_foundation.sql` and are embedded in the app
- **Reset:** close the app and delete the `.sqlite3` file. It is recreated on next launch
- `QCU_SDOTS/db/qcu_sdots_db.sql` is the old MySQL dump, kept for reference only

<details>
<summary><b> Running the tests</b></summary>

From the repo root:

```bash
python tests/verify_sqlite_schema.py
powershell -File tests/verify_sqlite_initialization.ps1
```

The PowerShell test needs a Debug build first.

</details>

---

## Project Structure

```
QCU_SDOTS/
├──  DatabaseModule.vb         → GetConnection() opens the SQLite database
├──  SqliteDatabase.vb         → DB creation, validation, shared SQL
├──  LoginForm.vb              → Login screen
├──  MainDashboardForm.vb      → Dashboard, navigation, export, logout
├──  UcLogOffense.vb           → Log offense
├──  UcSanctionTracker.vb      → Sanction monitoring
├──  UcSearchRecords.vb        → Record search
├──  UcClearanceGenerator.vb   → Clearance certificate
└──  db/001_foundation.sql     → SQLite schema + seed data
tests/                           → Schema & initialization checks
```

---

## Known Limitations

- Passwords are stored in plain text. Add hashing before real deployment
- New sanctions use the schema's default deadline (`2026-12-15`)
- Old MySQL NuGet packages are still referenced but unused and can be removed

---


---

<div align="center">

Made for **Quezon City University** 

</div>
