# Testing

## Automated checks (no database required)

Build the solution in Visual Studio 2022, then run:

```powershell
.\tests\EKontakt.Tests\bin\Release\EKontakt.Tests.exe
```

Use `Debug` instead of `Release` if you built the Debug configuration. The console harness exercises input validation and the SQL LIKE search-pattern helper; it does not connect to a database.

## Manual integration checklist

Set up the **empty EKontaktDemo** database using the README. Use fictional contacts only.

| Test | Expected result |
| --- | --- |
| Launch with a valid connection | Contact grid and both category selectors load |
| Add a contact with the required fields | A new row appears with an auto-generated ID |
| Add with a blank name or invalid phone | A validation message appears without inserting |
| Select an existing contact | Form populates with its details and category |
| Update the selected contact and category | Changes persist after refresh |
| Search for a name, phone, address or category | Matching contacts appear; quotes and wildcard characters are treated as data |
| Change the separate category filter | Only contacts within that category appear |
| Attempt to update or delete without selection | The app asks the user to select a contact |
| Cancel a delete confirmation | The contact remains |
| Confirm a delete | The selected row is removed |
| Click Clear | Editor fields and selected ID are cleared |
| Start with an invalid connection | A readable error appears rather than silent failure |

The application and test harness build on .NET Framework 4.8. Database integration and WinForms interaction checks must be performed with a working SQL Server instance. This is a local academic project, not a production deployment.
