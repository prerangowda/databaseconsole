using System;
using Microsoft.Data.SqlClient;

namespace learningDb
{
    internal class Program
    {
        // Change Database1 to your actual DB name where Books table exists
        static string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=LearningDB;Trusted_Connection=True;";

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== Book Management =====");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. View Books");
                Console.WriteLine("3. Update Book");
                Console.WriteLine("4. Delete Book");
                Console.WriteLine("5. Exit");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddBook();
                        break;
                    case "2":
                        ViewBooks();
                        break;
                    case "3":
                        UpdateBook();
                        break;
                    case "4":
                        DeleteBook();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("❌ Invalid choice!");
                        break;
                }
            }
        }

        static void AddBook()
        {
            Console.Write("Enter Book ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❌ Invalid ID input.");
                return;
            }

            Console.Write("Enter ISBN: ");
            string isbn = Console.ReadLine();

            Console.Write("Enter Author: ");
            string author = Console.ReadLine();

            Console.Write("Enter Book Name: ");
            string bookName = Console.ReadLine();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 🔎 Check for duplicate Id or ISBN
                    string checkQuery = "SELECT COUNT(*) FROM Books WHERE Id=@Id OR ISBN=@ISBN";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Id", id);
                        checkCmd.Parameters.AddWithValue("@ISBN", isbn);

                        int exists = (int)checkCmd.ExecuteScalar();
                        if (exists > 0)
                        {
                            Console.WriteLine("❌ A book with this ID or ISBN already exists.");
                            return;
                        }
                    }

                    // ✅ Insert new book
                    string query = "INSERT INTO Books (Id, ISBN, Author, BookName) VALUES (@Id, @ISBN, @Author, @BookName)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@ISBN", isbn);
                        cmd.Parameters.AddWithValue("@Author", author);
                        cmd.Parameters.AddWithValue("@BookName", bookName);
                        cmd.ExecuteNonQuery();
                    }

                    Console.WriteLine("✅ Book added successfully!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
        }

        static void ViewBooks()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, ISBN, Author, BookName FROM Books";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\n--- Book List ---");
                        while (reader.Read())
                        {
                            Console.WriteLine($"{reader["Id"]} | {reader["ISBN"]} | {reader["Author"]} | {reader["BookName"]}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
        }

        static void UpdateBook()
        {
            Console.Write("Enter Book ID to Update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❌ Invalid ID input.");
                return;
            }

            Console.Write("Enter New Book Name: ");
            string bookName = Console.ReadLine();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Books SET BookName=@BookName WHERE Id=@ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BookName", bookName);
                        cmd.Parameters.AddWithValue("@ID", id);
                        int rows = cmd.ExecuteNonQuery();
                        Console.WriteLine(rows > 0 ? "✅ Book updated!" : "❌ Book not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
        }

        static void DeleteBook()
        {
            Console.Write("Enter Book ID to Delete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❌ Invalid ID input.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Books WHERE Id=@ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        int rows = cmd.ExecuteNonQuery();
                        Console.WriteLine(rows > 0 ? "🗑️ Book deleted!" : "❌ Book not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
        }
    }
}
