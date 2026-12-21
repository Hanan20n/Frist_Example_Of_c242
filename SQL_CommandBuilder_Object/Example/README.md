# Practical Example — SQL CommandBuilder Object

This folder contains a small C# console example that demonstrates how the ADO.NET `SqlCommandBuilder` works with `SqlDataAdapter` and `DataTable`.

## Files

- `DatabaseSetup.sql` — creates the `CommandBuilderDB` database, the `Students` table, and sample records.
- `Program.cs` — connects to SQL Server, loads student records, displays the generated SQL commands, and demonstrates INSERT, UPDATE, and DELETE operations.
- `Screenshots/` — contains a README guide describing the screenshots to capture from the practical example.

## Requirements

- SQL Server and SQL Server Management Studio (SSMS).
- Visual Studio or another C# development environment.
- .NET with the `Microsoft.Data.SqlClient` NuGet package.

## How to run

1. Open SQL Server Management Studio.
2. Open and execute `DatabaseSetup.sql`.
3. In Visual Studio, create a C# Console App.
4. Install the NuGet package `Microsoft.Data.SqlClient`.
5. Copy the contents of `Program.cs` into the project.
6. Replace `YOUR_SERVER_NAME` in the connection string with your SQL Server instance name.
7. Run the program and review the generated SQL commands and execution results.

## Important note

The example modifies the database by inserting, updating, and deleting sample student records. Run it on the practice database created by the supplied SQL script, not on important production data.
