# Design and database

The uploaded .NET Framework 4.5 application had empty MainPage, StudentLogin and StaffLogin code-behind classes. The generated Books dataset described ID, Title and Author. The remake retains those fields and the student profile and checked-out items concept. The lending rules and sample records are new.

## Code map

- Desktop/Program resolves the per-user data directory and owns application lifetime.
- Desktop/MainForm binds the tabs and handles selection. ViewControls builds shared controls.
- Core/Domain defines Book, Student and Loan. The loan status uses the local calendar date.
- Core/Services/LibraryService validates input and sets due dates.
- Core/Data/LibraryRepository owns parameterised statements and maps results.
- Core/Data/Database manages connections and statements. NativeSqlite binds the operating system SQLite API through UTF-16 calls. Windows uses winsqlite3.dll and Linux tests use libsqlite3.so.0.
- Core/Data/Schema.sql is embedded in the assembly. Initialisation runs inside a write transaction. Keep statements simple because the initializer splits on semicolons.

## Storage rules

Each physical copy gets a distinct integer ID. Student IDs are unique under SQLite NOCASE comparison. Loans reference both tables. A partial unique index on book where returned is null prevents concurrent active loans for a copy. Returning a copy stamps the original loan and retains its history. Availability is derived from open loans. Dates use ISO calendar format. The due date itself is still on time.

For this small collection, grids load complete lists synchronously. Reopen after external changes. Schema version 1 seeds once. Future schema changes require an explicit migration.
