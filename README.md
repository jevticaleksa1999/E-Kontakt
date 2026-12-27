# E-Kontakt — Desktop Contact Manager

A Windows Forms academic project for managing personal and business contacts. The application uses C#, .NET Framework 4.8, ADO.NET and Microsoft SQL Server. The user interface is in Serbian.

## Application preview

![E-Kontakt desktop application](Preview.png)

Screenshot of the original interface with fictional contact data.

## Features

- Create, browse, update and delete contacts with automatically generated IDs.
- Store contact name, telephone number, address, gender (optional), and category.
- Search by multiple contact fields and filter by personal or business category.
- Populate the editor from a selected grid row, validate input, and confirm deletion.
- Parameterized SQL statements, deterministic disposal of database resources, and user-facing error messages.

## Technology stack

- C# · .NET Framework 4.8 · Windows Forms
- Microsoft SQL Server · ADO.NET (`System.Data.SqlClient`)
- Visual Studio 2022 · SQL Server Management Studio (optional)

## Project structure

```text
EKontakt.sln
src/EKontakt/          WinForms application and resources
├── Models/            Contact data model
├── Repositories/      SQL Server data access
├── Services/          Validation and search helpers
└── Properties/        Visual Studio resource and assembly metadata
database/schema.sql    Empty demo database and contact categories
tests/EKontakt.Tests/  Automated validation and search helper tests
docs/                  Integration test checklist
```

## Running locally

Requirements: Windows, Visual Studio 2022 with the **.NET desktop development** workload and .NET Framework 4.8 targeting pack, and a running SQL Server instance (for example SQL Server Express).

1. Clone the repository and open `EKontakt.sln` in Visual Studio.
2. Connect to your local SQL Server in SSMS and execute `database/schema.sql`. It creates a separate `EKontaktDemo` database and initializes the two categories. No real contact records are included. Do not import it into an existing database with your personal contacts.
3. The default connection in `src/EKontakt/App.config` uses the local `SQLEXPRESS` instance, Windows authentication, and the `EKontaktDemo` database. Adjust the instance name if needed. For a local-only custom connection, set the `EKONTAKT_CONNECTION_STRING` environment variable before launching Visual Studio instead of committing passwords.
4. Set `EKontakt` as the startup project, build the solution, and press **F5**.

The included connection string has no credentials. The schema is reconstructed from the original source and is intended for demonstration; it is not a database backup. The app is designed for local educational use and is not a production contact storage solution.

## Testing

The solution includes a dependency-free console test project for input validation and SQL search-pattern escaping. See [the test checklist](docs/TESTING.md) for the commands and manual database/UI checks.

## Author

Aleksa Jevtić — Bachelor of Information Technology
