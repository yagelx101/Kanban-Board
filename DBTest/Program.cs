using System;
using System.Data.SQLite;

class Program {
    static void Main() {
        string path = "C:\\Users\\yagel\\githubRepos\\kanban-2025-12\\kanban.db";
        string connStr = $"Data Source={path}; Version=3;";
        using (var connection = new SQLiteConnection(connStr)) {
            SQLiteCommand command = new SQLiteCommand(null, connection);
            command.CommandText = "DELETE FROM Users;";
            try {
                connection.Open();
                command.ExecuteNonQuery();
                Console.WriteLine("Deleted from Users successfully.");
            } catch (Exception ex) {
                Console.WriteLine("ERROR: " + ex.Message);
            }
        }
    }
}
