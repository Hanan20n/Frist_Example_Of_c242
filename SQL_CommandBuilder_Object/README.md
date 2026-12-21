# SQL CommandBuilder Object

This folder contains the research and practical documentation for the **SQL CommandBuilder Object** assignment in C# Programming I.

## Folder contents

| Item | Description |
|---|---|
| `SQL_CommandBuilder_Object_Research.docx` | A detailed research document explaining the SQL CommandBuilder Object, its purpose, how it works with ADO.NET, its methods and properties, requirements, advantages, limitations, and references. |
| `Screenshots/` | A folder reserved for practical screenshots. Its README explains which screenshots should be captured and what each one must demonstrate. |
| `README.md` | This overview of the assignment folder and its contents. |

## Assignment overview

The topic focuses on the SQL Server `SqlCommandBuilder` class in ADO.NET. It explains how the command builder works with `SqlDataAdapter` and database schema information to generate the common SQL commands:

- **INSERT** — adds a new record.
- **UPDATE** — modifies an existing record.
- **DELETE** — removes a record.

The research document also explains the roles of `SqlConnection`, `SqlDataAdapter`, and `DataTable`, the command builder's important methods and properties, and situations where manually written SQL commands may be more appropriate.

## Practical example

The practical concept used for this assignment is a **Student Management System**. A SQL Server database named `CommandBuilderDB` contains a `Students` table with a primary key and student details. A C# application uses ADO.NET components to retrieve records, make changes in a DataTable, and apply those changes through `SqlDataAdapter.Update()`.

## Screenshots

The screenshots are not included yet. They will be added after the practical example is run and the actual results are captured. See [Screenshots/README.md](Screenshots/README.md) for the four recommended screenshots and instructions for capturing them.

## References

- [Microsoft Learn — Generate Commands with CommandBuilders](https://learn.microsoft.com/en-us/sql/connect/ado-net/generate-commands-with-commandbuilders)
- [Microsoft Learn — SqlCommandBuilder Class](https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlcommandbuilder)
- [Microsoft Learn — ADO.NET](https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/)
