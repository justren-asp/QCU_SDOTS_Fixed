<div align="center">

<img src="QCU_SDOTS/Resources/qcu_logo.png" alt="QCU Logo" width="120" />

# QCU SDOTS

### Student Disciplinary Offense Tracking System

*Log offenses. Track sanctions. Issue clearances. Manage records. All in one desktop app.*

![VB.NET](https://img.shields.io/badge/VB.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.8-1D3F9E?style=for-the-badge)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![Windows](https://img.shields.io/badge/Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white)

[Features](#features) • [User Roles](#user-roles) • [Quick Start](#quick-start) • [Database](#database) • [Structure](#project-structure)

</div>

---

## Features

| Module | What it does |
|---|---|
| **Login** | Secure sign-in with optional "Remember me"; blocks inactive accounts |
| **Dashboard** | Live counts of offenses and sanctions, plus recent records |
| **Log Offense** | Minor/Major categories, warning levels, sanctions, up to 3 proof files |
| **Auto-Escalation** | A student's 3rd minor offense becomes a major offense automatically |
| **Sanction Tracker** | Update status, community service hours, and officer remarks |
| **Search Records** | Filter by student, department, offense, or status |
| **Clearance Generator** | Check eligibility and preview the clearance certificate |
| **Maintenance** *(Admin only)* | Add and edit students, courses/departments, and user accounts |
| **CSV Export** | Export all active disciplinary records |
| **Offline Mode** | If the database file can't be opened, the app falls back to temporary in-memory data and shows a warning |
| **Log Out** | One click from the sidebar back to the login screen |

### Maintenance (Admin only)

The Maintenance page has three tabs:

- **Students**: add or edit students, search by ID, name, course, or section, and set a student Active or Inactive
- **Courses / Departments**: add or edit courses and mark them Active or Inactive. Each course shows how many students belong to it
- **User Accounts**: create accounts for discipline officers or other admins, reset passwords, and activate or deactivate accounts

Safety rules built in:

- Usernames must be at least 3 characters with no spaces, and passwords at least 6 characters
- Leaving the password boxes empty while editing a user keeps the current password
- Duplicate course codes, student IDs, and usernames are rejected
- You can't remove your own admin access or deactivate your own account, and there must always be at least one active admin

---

## User Roles

| Role | Access |
|---|---|
| **Admin** | Everything, including the Maintenance page |
| **Discipline Officer** | Dashboard, Log Offense, Sanction Tracker, Search Records, Clearance Generator, CSV Export. The Maintenance button is hidden and access is blocked |

The signed-in user's name and role are shown on the dashboard.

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

### Default Logins

| Role | Username | Password |
|:----:|:--------:|:--------:|
| Admin | `admin` | `admin123` |
| Discipline Officer | `officer` | `officer123` |

> [!CAUTION]
> These two accounts are created automatically on first run while the users table is empty. Change both passwords (Maintenance → User Accounts) before real use.

---

## Database

No database server needed. SQLite is created automatically on first launch:

```
%LocalAppData%\QCU_SDOTS\qcu_sdots.sqlite3
```

- Schema and starter data (departments, offenses, warnings, sanctions, sample students) live in `QCU_SDOTS/db/001_foundation.sql` and are embedded in the app
- The database is checked on every open (app ID and schema version), and foreign keys are always enforced
- **Reset:** close the app and delete the `.sqlite3` file. It is recreated on next launch
- **Offline mode:** if the file can't be created or opened (for example, a locked or read-only folder), the app uses a temporary in-memory database. A warning appears at login and a red "OFFLINE" tag shows in the top bar (hover it to see the reason). Nothing is saved in this mode
- "Remember me" stores only the username, in `%LocalAppData%\QCU_SDOTS\remember_user.txt`
- `QCU_SDOTS/db/qcu_sdots_db.sql` is the old MySQL dump, kept for reference only

<details>
<summary><b>Running the tests</b></summary>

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
├── DatabaseModule.vb         → GetConnection() opens the SQLite database
├── SqliteDatabase.vb         → DB creation, validation, offline mode, shared SQL, default users
├── Session.vb                → Who is logged in (user, role, IsAdmin)
├── UiKit.vb                  → Shared colors and control builders for Maintenance screens
├── MaintenanceData.vb        → All SQL for Maintenance (courses, students, users)
├── LoginForm.vb              → Login screen
├── MainDashboardForm.vb      → Dashboard, navigation, export, logout
├── UcLogOffense.vb           → Log offense
├── UcSanctionTracker.vb      → Sanction monitoring
├── UcSearchRecords.vb        → Record search
├── UcClearanceGenerator.vb   → Clearance certificate
├── UcMaintenance.vb          → Maintenance page (tab container, admin only)
├── UcMaintStudents.vb        → Maintenance: Students tab
├── UcMaintDepartments.vb     → Maintenance: Courses / Departments tab
├── UcMaintUsers.vb           → Maintenance: User Accounts tab
└── db/001_foundation.sql     → SQLite schema + seed data
tests/                           → Schema & initialization checks
```

---

## Known Limitations

- Passwords are stored in plain text (the `password_hash` column holds the raw password). Add hashing before real deployment
- New sanctions use the schema's default deadline (`2026-12-15`)
- Courses and users can be deactivated but not deleted
- Old NuGet packages (`MySql.Data` and its dependencies, plus `Guna.UI2.WinForms`) are still referenced but not used by any code, and can be removed

---

<div align="center">

Made for **Quezon City University**

</div>
