# Library Desk

A VB.NET Windows Forms remake of the Library Management System college project. Register a student, add a physical copy, issue it for 14 days and record its return. The student profile shows active, overdue and returned loans.

## Run on Windows

Install the .NET 10 SDK on Windows 11. Extract the ZIP before launching **Run.cmd**. Alternatively open this directory in VS Code and select **Terminal → Run Task → Run Library Desk**. In Visual Studio with .NET 10 support, open LibraryDesk.sln and set Desktop as the startup project.

From the repository root in PowerShell

```powershell
dotnet build LibraryDesk.sln
dotnet run --project tests
dotnet run --project src/Desktop
```

The tests are an executable that uses a temporary database. A successful run prints “Library tests passed”.

## First run

1. In Catalogue, select a title and issue it to S001. Confirm the student's name.
2. Check the due date in Loans. Restart the app and verify the loan persists.
3. Under Students, select S001 and open the profile. Return the copy under Loans and check availability in Catalogue.
4. Register a second student and add a copy. Select the intended borrower before confirming each issue.

The first launch creates `%LOCALAPPDATA%\LibraryDesk\library.db` with two books and a demo student. To reset, close all instances and rename the database to keep a backup. No Access installation, server, credentials or database download is needed.

## Scope

This is a local, single-operator teaching app. Anyone who can run it can see and edit circulation data. Use fictional records. Student profile is a staff lookup. No separate sign-in, fines, reservations or Access data import is implemented. The original archive is unchanged.

See [design and database notes](docs/Design.md).
