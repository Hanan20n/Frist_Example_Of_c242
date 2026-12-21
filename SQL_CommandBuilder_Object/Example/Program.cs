using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SqlCommandBuilderExample
{
    internal class Program
    {
        static void Main()
        {
            // Change the server name to match your SQL Server instance.
            string connectionString =
                @"Server=YOUR_SERVER_NAME;Database=CommandBuilderDB;Trusted_Connection=True;TrustServerCertificate=True;";

            using SqlConnection connection = new SqlConnection(connectionString);

            string selectQuery =
                "SELECT StudentID, FullName, Age FROM Students";

            using SqlDataAdapter adapter =
                new SqlDataAdapter(selectQuery, connection);

            // CommandBuilder generates INSERT, UPDATE, and DELETE commands.
            using SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

            DataTable students = new DataTable();

            connection.Open();
            adapter.Fill(students);

            Console.WriteLine("INITIAL STUDENT RECORDS");
            DisplayStudents(students);

            Console.WriteLine("\nGENERATED SQL COMMANDS");
            Console.WriteLine("INSERT: " + builder.GetInsertCommand().CommandText);
            Console.WriteLine("UPDATE: " + builder.GetUpdateCommand().CommandText);
            Console.WriteLine("DELETE: " + builder.GetDeleteCommand().CommandText);

            // INSERT: add a new student to the DataTable.
            DataRow newStudent = students.NewRow();
            newStudent["FullName"] = "Hodan Mohamed";
            newStudent["Age"] = 19;
            students.Rows.Add(newStudent);
            adapter.Update(students);
            Console.WriteLine("\nA new student was inserted.");

            // Reload the table so the next operations use current database values.
            students.Clear();
            adapter.Fill(students);

            // UPDATE: change the first student's age.
            if (students.Rows.Count > 0)
            {
                students.Rows[0]["Age"] = Convert.ToInt32(students.Rows[0]["Age"]) + 1;
                adapter.Update(students);
                Console.WriteLine("A student record was updated.");
            }

            // Reload before DELETE.
            students.Clear();
            adapter.Fill(students);

            // DELETE: remove the last student from the DataTable.
            if (students.Rows.Count > 0)
            {
                students.Rows[students.Rows.Count - 1].Delete();
                adapter.Update(students);
                Console.WriteLine("A student record was deleted.");
            }

            students.Clear();
            adapter.Fill(students);

            Console.WriteLine("\nFINAL STUDENT RECORDS");
            DisplayStudents(students);
            Console.WriteLine("\nAll CommandBuilder operations completed.");
        }

        static void DisplayStudents(DataTable students)
        {
            foreach (DataRow row in students.Rows)
            {
                Console.WriteLine(
                    $"ID: {row["StudentID"]}, Name: {row["FullName"]}, Age: {row["Age"]}");
            }
        }
    }
}
