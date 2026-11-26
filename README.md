# Fitness Center Management System

A reconstructed offline desktop application based on the VB.NET source-code pages and WinForms UI screenshots supplied for the original Fitness Center Management System.

The project is written in **VB.NET Windows Forms** and stores data in a local **Microsoft SQL Server** database. It is intended to be opened and built in Visual Studio on Windows.

## What is included

- Login screen and password change.
- Dashboard with member, employee, equipment and fee totals.
- Member registration, search, update and delete.
- Employee management.
- Equipment management, including plan association and availability/condition.
- Fitness program management.
- Membership plan management.
- Member-to-program enrolments.
- Fee payments, balance calculation and printable fee receipts.
- Employee salary payments and printable payslips.
- Printable member, employee, equipment, program enrolment, plan, fees and salary reports.
- SQL Server database creation script and GitHub `.gitignore`.

The UI follows the supplied screenshots: a dark navigation sidebar, light content workspace, list/detail forms, and print-oriented reports. The application runs locally and does not require a web service or internet connection after the required software has been installed.

## Requirements

1. Windows 10 or Windows 11.
2. Visual Studio 2022 with the **.NET desktop development** workload.
3. .NET Framework 4.8 Developer Pack / targeting pack.
4. Microsoft SQL Server LocalDB (usually installed with Visual Studio) or SQL Server Express.
5. SQL Server Management Studio (SSMS) is recommended for running the database script.

## First-time setup

### 1. Create the database

1. Start SQL Server LocalDB or your SQL Server Express instance.
2. Open `Database/CreateDatabase.sql` in SQL Server Management Studio.
3. Execute the complete script.
4. Confirm that a database named `GymManagementDB` has been created.

The script creates the tables, ID sequences, indexes and three starter membership plans. It also creates the first administrator login.

### 2. Check the connection string

Open `App.config` and check the `GymDb` connection string.

Default (Visual Studio LocalDB):

```xml
<add name="GymDb"
     connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=GymManagementDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True"
     providerName="System.Data.SqlClient" />
```

For a standard SQL Server Express installation, change the data source to the instance installed on your computer, commonly:

```xml
Data Source=.\SQLEXPRESS;Initial Catalog=GymManagementDB;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True
```

The Windows account running the application must have permission to connect to the database.

### 3. Open and run the application

1. Open `GymManagementSystem.sln` in Visual Studio.
2. Set `GymManagementSystem` as the startup project if Visual Studio has not already done so.
3. Build the solution.
4. Press **F5** to run.

### 4. Initial login

```text
Username: admin
Password: Gym@12345
```

Change the password from **Change password** in the left navigation after the first login. Passwords are stored as PBKDF2 hashes with per-user salts; the plain-text password is not stored in the database.

## Project structure

```text
GymManagementSystem/
|-- GymManagementSystem.sln
|-- GymManagementSystem.vbproj
|-- App.config
|-- Program.vb
|-- LoginForm.vb
|-- MainForm.vb
|-- DashboardView.vb
|-- CrudForm.vb
|-- EntryForm.vb
|-- ModuleCatalog.vb
|-- ReportsForm.vb
|-- PrintHelper.vb
|-- ChangePasswordForm.vb
|-- Db.vb
|-- PasswordHasher.vb
|-- Theme.vb
|-- Database/
|   `-- CreateDatabase.sql
|-- Docs/
|   `-- RECONSTRUCTION_NOTES.md
`-- README.md
```

### Main code files

| File | Responsibility |
|---|---|
| `Program.vb` | Starts the login flow and main application. |
| `LoginForm.vb` | Authenticates the administrator against `AppUsers`. |
| `MainForm.vb` | Main window, sidebar navigation and embedded screens. |
| `DashboardView.vb` | Summary cards and recent fee payments. |
| `ModuleCatalog.vb` | Field definitions and SQL list queries for each management module. |
| `CrudForm.vb` | Shared create, read, update, delete, search and document actions. |
| `EntryForm.vb` | Dynamically creates data-entry controls from module definitions. |
| `ReportsForm.vb` | Report selection and tabular report preview. |
| `PrintHelper.vb` | Print preview and printing for reports, receipts and payslips. |
| `Db.vb` | Central SQL Server connection and parameterized query helpers. |
| `PasswordHasher.vb` | PBKDF2 password hashing and verification. |
| `ChangePasswordForm.vb` | Secure password update screen. |
| `Theme.vb` | Shared colours, fonts, buttons and grid styling. |

## Database tables

| Table | Purpose |
|---|---|
| `AppUsers` | Application login accounts. |
| `Members` | Member personal details and membership plan. |
| `Employees` | Employee contact, designation and salary details. |
| `Equipment` | Equipment, supplier, purchase, price, quantity and condition. |
| `Programs` | Fitness classes and programs. |
| `Plans` | Membership plans, duration and fee amount. |
| `ProgramEnrollments` | Member enrolments into programs. |
| `Fees` | Member fee payments and outstanding balances. |
| `Salaries` | Employee salary payments. |

IDs are generated through SQL Server sequences. Example formats are `MID00001`, `EID00001`, `EQP00001`, `PRG00001`, `PLN00004`, `ENR00001`, `FEE00001` and `SAL00001`.

## Printing

The original screenshots show Crystal Reports-style output for reports, fee receipts and payslips. The supplied code scan does not contain the original `.rpt` report templates or their data definitions. This reconstruction uses the Windows Forms `PrintDocument` API to provide print preview and printing without requiring Crystal Reports to be installed.

Reports are generated from the live SQL Server tables. Select a report, then choose **Print Preview** or **Print**. In the Fees and Salary Payments screens, select a row and use **Print Receipt** or **Print Payslip**.

## Notes and limitations

- This is a **reconstruction**, not a recovery of the exact original source. The code PDF contains only selected code sections, while the UI PDF contains screenshots for additional screens. Missing forms, event handlers, database definitions and report templates had to be implemented from the visible fields and workflow.
- The original scanned code concatenates user values into SQL statements. This project uses parameterized SQL commands instead.
- The original scan passes login credentials into its connection helper. This project instead uses a local `AppUsers` table and Windows Integrated Authentication for the SQL Server connection.
- The project targets **.NET Framework 4.8** and is a Windows desktop application. It cannot run natively on macOS or Linux.
- The data remains in the SQL Server database, not in the project folder. Back up the database separately before reinstalling Windows or moving computers.
- This is a desktop starter system. Before using it for a real commercial gym, add role-based permissions, audit logs, scheduled backups, stronger deployment controls and a formal privacy/security review.

## Backup reminder

To back up data in SSMS: right-click `GymManagementDB` → **Tasks** → **Back Up...** → choose a `.bak` destination. Keep the backup outside the project repository. Do not commit database backups, member data or passwords to GitHub.
