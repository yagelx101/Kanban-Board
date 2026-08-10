using IntroSE.Kanban.Backend.ServiceLayer;
class Program {
    static void Main() {
        var sf = new ServiceFactory();
        sf.DeleteData();
        System.Console.WriteLine("Database cleaned successfully!");
    }
}
