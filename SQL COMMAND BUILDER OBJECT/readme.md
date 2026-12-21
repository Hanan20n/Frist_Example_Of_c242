SQL COMMAND BUILDER OBJECT
Research Document | C# Programming – ADO.NET
1. Introduction
SQL CommandBuilder Object is a class in ADO.NET that helps an application generate SQL INSERT, UPDATE, and DELETE commands automatically. It works with a data adapter and uses the SELECT command and database schema information to build the commands needed to send changes back to a database.
2. What is SQL CommandBuilder?
In ADO.NET, a command builder is associated with a data adapter. For SQL Server, the provider-specific class is SqlCommandBuilder from the Microsoft.Data.SqlClient (or System.Data.SqlClient in older projects) namespace. After it is associated with a SqlDataAdapter that has a suitable SELECT command, it can generate the adapter's INSERT, UPDATE, and DELETE commands.
3. Why is it used?
•	To reduce the need to write routine INSERT, UPDATE, and DELETE SQL statements manually.
•	To save development time for straightforward single-table data operations.
•	To help apply changes made to a DataTable or DataSet back to the database.
•	To work with the disconnected data model provided by ADO.NET.
4. Main ADO.NET components
Component	Purpose
SqlConnection	Creates a connection to SQL Server.
SqlDataAdapter	Retrieves data and applies changes between a DataTable and the database.
SqlCommandBuilder	Generates INSERT, UPDATE, and DELETE commands for the data adapter.
DataTable	Stores a table of data in memory while the application works with it.
5. How does SQL CommandBuilder work?
1.	Create and configure a SqlConnection.
2.	Create a SqlDataAdapter using a SELECT statement for a single table.
3.	Create a SqlCommandBuilder and associate it with the SqlDataAdapter.
4.	Call Fill() to load the selected records into a DataTable.
5.	Add, edit, or mark rows for deletion in the DataTable.
6.	Call SqlDataAdapter.Update() to apply the pending changes to the database.
When Update() is called, the adapter uses its INSERT, UPDATE, or DELETE command for each changed row. The CommandBuilder supplies these commands when they have not been explicitly provided by the developer.
6. Important methods
Method	Explanation
GetInsertCommand()	Returns the generated INSERT command.
GetUpdateCommand()	Returns the generated UPDATE command.
GetDeleteCommand()	Returns the generated DELETE command.
RefreshSchema()	Refreshes the schema information used by the command builder and regenerates commands.
Dispose()	Releases resources held by the object; commonly handled with a using statement.
7. Important properties
•	DataAdapter: identifies the data adapter associated with the command builder.
•	QuotePrefix: specifies the opening character used to quote database identifiers.
•	QuoteSuffix: specifies the closing character used to quote database identifiers.
•	ConflictOption: controls how the generated UPDATE and DELETE commands check for concurrency conflicts.
8. Requirements and limitations
The data adapter must have a suitable SELECT command. The query should normally select columns from one table, and the table should expose a primary key or unique key so that individual rows can be identified. CommandBuilder is convenient for simple single-table operations, but it is not designed to generate commands for complex multi-table joins or every custom database rule. For complex operations, developers should write explicit commands or stored procedures.
9. Difference between SqlDataAdapter and SqlCommandBuilder
SqlDataAdapter	SqlCommandBuilder
Moves data between the database and in-memory tables.	Generates the INSERT, UPDATE, and DELETE commands that the adapter can use.
Can use Fill() and Update() to retrieve and save changes.	Uses schema information from the adapter's SELECT query to build commands.
10. Conclusion
SQL CommandBuilder is useful when an application needs straightforward updates to a single database table. It works with SqlDataAdapter and DataTable to generate common SQL commands and apply changes to SQL Server. Understanding the relationship between these components is essential to understanding how CommandBuilder works.
11. References
•	Microsoft Learn – Generate Commands with CommandBuilders: https://learn.microsoft.com/en-us/sql/connect/ado-net/generate-commands-with-commandbuilders
•	Microsoft Learn – SqlCommandBuilder Class: https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlclient.sqlcommandbuilder
•	Microsoft Learn – ADO.NET: https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/
