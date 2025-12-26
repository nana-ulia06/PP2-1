using DAL12_MSSQLXG;
using DAL12_JSONXG;
using GREPO;

class Program
{
    static void Main()
    {
        Console.WriteLine("Testing Json Generic");
        TestJSONXG();

        Console.WriteLine("Testing SQL Generic");
        TestMSSQLGXG();
    }

    public static void TestJSONXG()
    {
        DAL12_JSONXG.Init.Execute();

        using (IRepository<WSref, Comment> repo = new DAL12_JSONXG.Repository())
        {
            Console.WriteLine("\nПолучение всех WSRefs:");
            repo.getAllWSRef().ForEach(wsRef =>
            {
                Console.WriteLine($"WSRefs: {wsRef.Id}: {wsRef.Url}, {wsRef.Description}, {wsRef.Minus}, {wsRef.Plus}");
            });

            Console.WriteLine("\nПолучение всех Comments:");
            repo.getAllComment().ForEach(comment =>
            {
                Console.WriteLine($"Comments {comment.Id}: {comment.Commtext}, {comment.Stamp}, {comment.WSrefId}");
            });

            Console.WriteLine("Добавление WSRef:");
            if (repo.addWSRef(new WSref() { Url = "https://www.belstu.by", Description = "БГТУ", Minus = 0, Plus = 0 })) Console.WriteLine("WSRefs: Add");
            else Console.WriteLine("WSRefs: Error Add");

            Console.WriteLine("Добавление Comment:");
            if (repo.addComment(new Comment() { WSrefId = 3, Commtext = "test", Stamp = DateTime.Now })) Console.WriteLine("Comments: Add");
            else Console.WriteLine("Comments: Error Add");

            Console.WriteLine("После добавления addWSRef, addComment");


            Console.WriteLine("\nПолучение всех WSRefs:");
            repo.getAllWSRef().ForEach(wsRef =>
            {
                Console.WriteLine($"WSRefs: {wsRef.Id}: {wsRef.Url}, {wsRef.Description}, {wsRef.Minus}, {wsRef.Plus}");
            });

            Console.WriteLine("\nПолучение всех Comments:");
            repo.getAllComment().ForEach(comment =>
            {
                Console.WriteLine($"Comments {comment.Id}: {comment.Commtext}, {comment.Stamp}, {comment.WSrefId}");
            });
        }
        Console.WriteLine("Finish\n\n");
    }

    public static void TestMSSQLGXG()
    {
        DAL12_MSSQLXG.Init.Execute();

        using (IRepository<WSref, Comment> repo = new DAL12_MSSQLXG.Repository())
        {
            Console.WriteLine("\nПолучение всех WSRefs:");
            repo.getAllWSRef().ForEach(wsRef =>
            {
                Console.WriteLine($"WSRefs: {wsRef.Id}: {wsRef.Url}, {wsRef.Description}, {wsRef.Minus}, {wsRef.Plus}");
            });

            Console.WriteLine("\nПолучение всех Comments:");
            repo.getAllComment().ForEach(comment =>
            {
                Console.WriteLine($"Comments {comment.Id}: {comment.Commtext}, {comment.Stamp}, {comment.WSrefId}");
            });

            Console.WriteLine("Добавление WSRef:");
            if (repo.addWSRef(new WSref() { Url = "https://www.belstu.by", Description = "БГТУ", Minus = 0, Plus = 0 })) Console.WriteLine("WSRefs: Add");
            else Console.WriteLine("WSRefs: Error Add");

            Console.WriteLine("Добавление Comment:");
            if (repo.addComment(new Comment() { WSrefId = 3, Commtext = "test", Stamp = DateTime.Now })) Console.WriteLine("Comments: Add");
            else Console.WriteLine("Comments: Error Add");

            Console.WriteLine("После добавления addWSRef, addComment");


            Console.WriteLine("\nПолучение всех WSRefs:");
            repo.getAllWSRef().ForEach(wsRef =>
            {
                Console.WriteLine($"WSRefs: {wsRef.Id}: {wsRef.Url}, {wsRef.Description}, {wsRef.Minus}, {wsRef.Plus}");
            });

            Console.WriteLine("\nПолучение всех Comments:");
            repo.getAllComment().ForEach(comment =>
            {
                Console.WriteLine($"Comments {comment.Id}: {comment.Commtext}, {comment.Stamp}, {comment.WSrefId}");
            });
        }
        Console.WriteLine("Finish\n\n");
    }
}