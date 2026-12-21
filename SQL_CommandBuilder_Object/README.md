# SQL CommandBuilder Object

This folder contains the research document and a practical C# example for the **SQL CommandBuilder Object** topic in C# Programming — ADO.NET.

## Folder contents

| File or folder | Description |
|---|---|
| `SQL_CommandBuilder_Object_Research.docx` | Research document covering the definition, purpose, ADO.NET components, workflow, methods, properties, requirements, limitations, comparison, conclusion, and references. |
| `Example/` | Practical example containing the SQL database setup script and C# console application. |
| `Example/Screenshots/` | Screenshot guide for the practical example. Actual screenshots will be added after the program is run. |

## What the practical example demonstrates

The example uses a SQL Server database named `CommandBuilderDB` and a `Students` table. The C# application uses:

- `SqlConnection` to connect to SQL Server.
- `SqlDataAdapter` to retrieve and update records.
- `SqlCommandBuilder` to generate INSERT, UPDATE, and DELETE commands.
- `DataTable` to hold and modify records in memory.

The program displays the generated SQL commands and demonstrates inserting, updating, and deleting student records.

## Screenshots

The screenshot folder contains instructions and suggested filenames. The screenshots themselves are intentionally not supplied: they must be captured from the actual database and program running on your computer.

See [Example/Screenshots/README.md](Example/Screenshots/README.md) for the screenshot requirements.

## How to use this folder

1. Read the research document.
2. Open the `Example` folder and follow its README.
3. Run the SQL setup script and C# program.
4. Capture the required screenshots and save them in `Example/Screenshots/`.

## References

- [Microsoft Learn — Generate Commands with CommandBuilders](https://learn.microsoft.com/en-us/sql/connect/ado-net/generate-commands-with-commandbuilders)
- [Microsoft Learn — SqlCommandBuilder Class](https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlcommandbuilder)
- [Microsoft Learn — ADO.NET](https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/)
