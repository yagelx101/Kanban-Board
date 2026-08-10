using System.IO;

public static class DbPathResolver {
    public static string Resolve() {
        string baseDir = System.AppDomain.CurrentDomain.BaseDirectory;
        string path = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\..\", "kanban.db"));
        
        // If the calculated path doesn't exist, try the base directory (fallback for frontend or direct run)
        if (!File.Exists(path)) {
            string altPath = Path.GetFullPath(Path.Combine(baseDir, "kanban.db"));
            if (File.Exists(altPath)) return altPath;
        }
        
        System.Console.WriteLine("RESOLVED DB PATH: " + path);
        return path;
    }
}
