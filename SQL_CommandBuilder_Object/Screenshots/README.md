# Screenshots Guide

This folder is reserved for **four actual screenshots** of the SQL CommandBuilder practical work. Capture the screenshots from your own computer after setting up the database and running the C# example. Do not use stock images or screenshots copied from another project.

## Screenshot 1 — Database and Students Table

**Suggested filename:** `01-Database-and-Students-Table.png`

**Where to capture it:** SQL Server Management Studio (SSMS).

**What to show:**
- Object Explorer with the `CommandBuilderDB` database expanded.
- The `Students` table under Tables.
- The table columns: `StudentID`, `FullName`, and `Age`.
- A query result showing the sample student records.

**Purpose:** Proves that the database and table required by the example have been created.

## Screenshot 2 — C# SqlCommandBuilder Implementation

**Suggested filename:** `02-CSharp-CommandBuilder-Code.png`

**Where to capture it:** Visual Studio, with the C# source file open.

**What to show:**
- The `SqlConnection` and connection string.
- The `SqlDataAdapter` with its SELECT statement.
- The creation of `SqlCommandBuilder` using the adapter.
- The `DataTable` and the call to `adapter.Fill(table)`.

**Purpose:** Shows how the application connects to the database and associates the command builder with the data adapter.

## Screenshot 3 — Automatically Generated SQL Commands

**Suggested filename:** `03-Generated-SQL-Commands.png`

**Where to capture it:** The running program's console output or debugger output.

**What to show:**
- The output of `GetInsertCommand().CommandText`.
- The output of `GetUpdateCommand().CommandText`.
- The output of `GetDeleteCommand().CommandText`.

**Purpose:** Demonstrates the central feature of the assignment: the command builder generates the INSERT, UPDATE, and DELETE commands from the adapter's SELECT query and table schema.

## Screenshot 4 — Program Execution and Results

**Suggested filename:** `04-Program-Execution-Results.png`

**Where to capture it:** The running C# console application.

**What to show:**
- The initial list of students.
- Confirmation messages for adding, updating, and deleting a student.
- The final completion message.

**Purpose:** Demonstrates that the example runs and that the adapter applies the DataTable changes to the database.

## Capture checklist

- [ ] Capture all four screenshots from the real application.
- [ ] Make sure text is readable and the relevant window is visible.
- [ ] Avoid cropping out important code or result messages.
- [ ] Save each image using the exact suggested filename.
- [ ] Place all four image files directly inside this `Screenshots` folder.
- [ ] Keep this README file in the folder.

Once the images have been added, the folder should look like this:

```text
Screenshots/
├── README.md
├── 01-Database-and-Students-Table.png
├── 02-CSharp-CommandBuilder-Code.png
├── 03-Generated-SQL-Commands.png
└── 04-Program-Execution-Results.png
```
