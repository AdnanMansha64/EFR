using MySql.Data.MySqlClient;

namespace StudentManagement;

class Program
{
    static void Main(string[] args)
    {
        string connectionString =
            "Server=127.0.0.1;" +
            "Port=3306;" +
            "Database=SchoolDB;" +
            "User ID=schoolapp;" +
            "Password=SchoolApp123!;";

        try
        {
            using var connection =
                new MySqlConnection(connectionString);

            connection.Open();

            Console.WriteLine("Connected to MySQL!");

            // 1. Create Students table
            string createTable = @"
                CREATE TABLE IF NOT EXISTS Students (
                    Id INT AUTO_INCREMENT PRIMARY KEY,
                    Name VARCHAR(100) NOT NULL,
                    Email VARCHAR(150) NOT NULL,
                    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                );";

            using (var command =
                new MySqlCommand(createTable, connection))
            {
                command.ExecuteNonQuery();
            }

            Console.WriteLine("Students table is ready!");

            // 2. Get student details
            Console.Write("Enter student name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter student email: ");
            string email = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Name and email are required.");
                return;
            }

            // 3. Insert student into database
            string insertQuery = @"
                INSERT INTO Students (Name, Email)
                VALUES (@Name, @Email);";

            using (var command =
                new MySqlCommand(insertQuery, connection))
            {
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Email", email);

                command.ExecuteNonQuery();
            }

            Console.WriteLine("\nStudent saved successfully!");

            // 4. Retrieve all students
            string selectQuery =
                "SELECT Id, Name, Email FROM Students;";

            using (var command =
                new MySqlCommand(selectQuery, connection))
            using (var reader = command.ExecuteReader())
            {
                Console.WriteLine("\n--- Student Records ---");

                while (reader.Read())
                {
                    Console.WriteLine(
                        $"ID: {reader["Id"]}, " +
                        $"Name: {reader["Name"]}, " +
                        $"Email: {reader["Email"]}"
                    );
                }
            }
        }
        catch (MySqlException ex)
        {
            Console.WriteLine("MySQL Error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

