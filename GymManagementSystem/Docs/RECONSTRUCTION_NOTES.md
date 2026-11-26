# Reconstruction notes

## Supplied references reviewed

### `code.pdf` - 5 scanned pages

The code pages show these surviving VB.NET features:

- Member registration user control (`Register`): validates phone/postal text, selects gender and plan, inserts a record into a member table, and generates a member ID from the existing records.
- Member record browsing (`Custcontrol`): loads members into a `DataGridView`, searches by member ID, opens an update/delete form when a row is selected, and refreshes the list.
- Member update/delete form (`Form6`): pre-populates member fields, updates the selected member, deletes the selected member, and loads plan names into a combo box.
- Member report (`Form12`): fills a data table and assigns it to a Crystal Reports report object / viewer.

These are visible on the five pages of the code PDF (printed pages 34-38). They establish the original member field names and the SQL Server + WinForms approach.

### `ui.pdf` - 14 scanned pages

The screen references show:

1. Login form.
2. Main administration/dashboard screen with a dark left navigation panel.
3. Member details list.
4. New member entry form.
5. Employee details and employee entry forms.
6. Equipment details and equipment entry forms.
7. Program details and program entry forms.
8. Plan details and plan entry forms.
9. Fee details and fee entry forms.
10. Fee receipt and payslip print layouts.
11. Report selection screen.
12. Member and employee reports.
13. Equipment availability and program reports.
14. Plan, fees and salary reports.

## Reconstructed modules

The project implements the screens listed above and adds a dedicated program-enrolment maintenance screen because the report screenshots refer to enrolled-program details. The management screens share a reusable CRUD form, while their fields and SQL queries are defined individually in `ModuleCatalog.vb`.

## Inferences and substitutions

- The PDFs do not provide the complete original database schema, all source files, all control names, the original connection helper, or the Crystal Reports `.rpt` templates.
- Table and field definitions for employees, equipment, programs, plans, fees and salaries were recreated from the field labels visible in the UI screenshots.
- A new `ProgramEnrollments` table supports the program-enrolment report.
- SQL Server sequences replace the original `MAX(MemberID)` approach for safer ID generation.
- Parameterized SQL replaces concatenated SQL strings.
- The Crystal Reports viewer is replaced by a built-in `PrintDocument` report renderer. Printed content is sourced from the same local SQL Server database.
- The new database is named `GymManagementDB`, and the connection string can be changed in `App.config`.

## Original-to-reconstructed mapping

| Original feature visible in reference | Reconstructed location |
|---|---|
| Login | `LoginForm.vb` |
| Main screen / navigation | `MainForm.vb` |
| Member details, new member, edit and delete | `ModuleCatalog.vb`, `CrudForm.vb`, `EntryForm.vb` |
| Employee details and entry | `ModuleCatalog.vb` (`Employees`) |
| Equipment details and entry | `ModuleCatalog.vb` (`Equipment`) |
| Program details and entry | `ModuleCatalog.vb` (`Programs`) |
| Plan details and entry | `ModuleCatalog.vb` (`Plans`) |
| Fees and receipt | `ModuleCatalog.vb` (`Fees`), `CrudForm.vb`, `PrintHelper.vb` |
| Salary and payslip | `ModuleCatalog.vb` (`Salaries`), `CrudForm.vb`, `PrintHelper.vb` |
| Report menu and report tables | `ReportsForm.vb`, `PrintHelper.vb` |
| SQL Server access | `Db.vb` |

## Before deployment

Run the SQL script against a local SQL Server instance, verify the connection string, log in with the starter account, and change the starter password. Test the CRUD and print workflows using sample data before importing any real records.
