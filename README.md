# Calibration Data Uploader
Loads calibration spreadsheet data into a SQL database (Windows Forms app).

Summary
- Purpose: Import calibration results, correction factors and SN factors from Excel into a database.
- UI: WinForms MDI app (main window opens `SensorLoadForm` and `CalCertForm`).

Prerequisites
- Windows with Microsoft Office (Excel) installed for `Microsoft.Office.Interop.Excel`.
- An OLE DB provider or compatible database driver for the target SQL store.
- Visual Studio (recommended) or MSBuild to build the solution.

Quick build & run (PowerShell)
```powershell
# Open solution in Visual Studio
# devenv Sen_load.sln
# Build from MSBuild
msbuild Sen_load.sln /p:Configuration=Debug
```

Key files
- Main window: [Main.cs](Main.cs) — creates and shows `SensorLoadForm` / `CalCertForm` as MDI children.
- Excel import: [WorkBook.cs](WorkBook.cs) — wraps `Microsoft.Office.Interop.Excel` interactions.
- Form handling import flow: [SensorLoadForm.cs](SensorLoadForm.cs) — opens file, reads via `WorkBook`, and inserts rows via `DbConn`.
- DB abstraction: [DbConn.cs](DbConn.cs) — uses `System.Data.OleDb` for queries and inserts; components set `DbConn.input` then call `InsertQuery()`.
- Domain model example: [CalCert.cs](CalCert.cs) — creates query dictionaries for certificate records.
- SQL helpers: [QueryBuilder.cs](QueryBuilder.cs) — helper to build `INSERT`/`UPDATE` SQL strings used across the app.

What changed (documentation)
- I added XML documentation comments to the core import and DB helpers to make the code easier to navigate for contributors and tools. Files updated include:
	- `DbConn.cs`, `Main.cs`, `SensorLoadForm.cs`, `CalCert.cs`, `WorkBook.cs`, `Result.cs`, `QueryBuilder.cs`
	- Interfaces and helpers: `IdbItem.cs`, `ISetResults.cs`, `GetAlpha.cs`, `FreqCalc.cs`, `EqType.cs`, `Equipment.cs`, `DbItem.cs`, `CreateLGRefNo.cs`

Developer notes
- Configure the DB connection: open `Program.cs` and construct `DbConn` with a valid OLE DB connection string (the sample placeholder must be replaced).
- Excel requirement: Excel must be installed for `Microsoft.Office.Interop.Excel` interop calls used by `WorkBook.cs`.
- Run flow: select an Excel file in the UI; `SensorLoadForm` maps rows to `Result` and calls `QueryBuilder.InsertInto()`; SQL strings are executed by `DbConn.InsertQuery()`.
- Safety: `QueryBuilder` emits raw SQL strings (no parameterization). Values are quoted by `Result.AddQuotes()` — review this area before using with external/untrusted inputs.

Next steps I can take
- Run a build to confirm no issues from comments and small refactors.
- Add XML comments to any remaining files you want documented.
- Create a short CONTRIBUTING note describing how to set the DB connection and Excel expectations.


Developer notes & patterns
- Database writes: components set `DbConn.input` to a SQL string and call `InsertQuery()`; inspect `DbConn.input` when debugging SQL.
- Excel: `WorkBook.OpenDoc()` returns results as arrays; `SensorLoadForm` maps columns to `Result` objects then uses `QueryBuilder.InsertInto()`.
- Concurrency: `DbConn` exposes async-returning `Task` methods but performs synchronous OleDb operations internally — expect blocking during DB/Excel work.
- Error handling: many catch blocks show `MessageBox.Show` and return `null`; check callers for null handling when modifying logic.





