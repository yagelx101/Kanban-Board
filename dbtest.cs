using System;
using System.Data.SQLite;

class Program {
    static void Main() {
        var conn = new SQLiteConnection("Data Source=C:\\Users\\yagel\\githubRepos\\kanban-2025-12\\kanban.db; Version=3;");
        conn.Open();
        var cmd = new SQLiteCommand("SELECT name FROM sqlite_master WHERE type='table';", conn);
        var reader = cmd.ExecuteReader();
        while(reader.Read()) {
            Console.WriteLine(reader.GetString(0));
        }
    }
}
