using GREPO;
using DAL12_MSSQLXG;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;

public class Program
{
    private static void Main(string[] args)
    {
        string connectionString = "Data Source=DUZHIK; Initial Catalog=SSSS; TrustServerCertificate=True; Integrated Security=True;";

        // Настройка DbContext с реальной базой данных
        var options = new DbContextOptionsBuilder<MSSQLXGContext>().UseSqlServer(connectionString).Options;

        Console.WriteLine("------>Start\n");

        InitializeData(options);

        Console.WriteLine("\n------>After Initialization");

        using (var context = new MSSQLXGContext(options))
        using (var repo = new Repository(context))
        {
            Console.WriteLine("\nAll Comments:");
            repo.getAllComment().ForEach(comment =>
            {
                Console.WriteLine($"{comment.Id}: {comment.Commtext}, {comment.Stamp}, {comment.WSrefId}");
            });

            Console.WriteLine("\nAll WSRefs:");
            repo.getAllWSRef().ForEach(wsRef =>
            {
                Console.WriteLine($"{wsRef.Id}: {wsRef.Url}, {wsRef.Description}, {wsRef.Minus}, {wsRef.Plus}");
            });

            Console.WriteLine("\nAdding new WSRef:");
            bool wsRefAdded = repo.addWSRef(new WSref
            {
                Url = "https://www.belstu.by/",
                Description = "БГТУ",
                Minus = 0,
                Plus = 1
            });
            Console.WriteLine($"WSRef added: {wsRefAdded}");

            Console.WriteLine("\nTesting GetCommentById with existing ID (1):");
            Comment? existingComment = repo.GetCommentById(1);
            if (existingComment != null)
                Console.WriteLine($"Found: {existingComment.Id}, {existingComment.Commtext}");

            Console.WriteLine("\nTesting GetCommentById with non-existing ID (1111):");
            Comment? nonExistingComment = repo.GetCommentById(1111);
            if (nonExistingComment == null)
                Console.WriteLine("Comment not found (expected)");

            Console.WriteLine("\nAdding new Comment:");
            bool commentAdded = repo.addComment(new Comment
            {
                WSrefId = 3,
                Commtext = "test",
                Stamp = DateTime.Now
            });
            Console.WriteLine(commentAdded ? "Comment added successfully" : "Failed to add comment");

            Console.WriteLine("\nAdding new Comment:");
            commentAdded = repo.addComment(new Comment
            {
                WSrefId = 123456,
                Commtext = "test",
                Stamp = DateTime.Now
            });
            Console.WriteLine(commentAdded ? "Comment added successfully" : "Failed to add comment");

            Console.WriteLine("\nUpdated WSRefs list:");
            repo.getAllWSRef().ForEach(wsRef =>
            {
                Console.WriteLine($"{wsRef.Id}: {wsRef.Url}, {wsRef.Description}, {wsRef.Minus}, {wsRef.Plus}");
            });
        }

        Console.WriteLine("\nFinish");
        Console.ReadLine();
    }
    private static void InitializeData(DbContextOptions<MSSQLXGContext> options)
    {
        using var context = new MSSQLXGContext(options);
        if (!context.WSRefs.Any())
        {
            var refs = new List<WSref>
                {
                    new WSref { Description = "Oracle", Url = "https://www.oracle.com", Minus = 0, Plus = 0 },
                    new WSref { Description = "Java", Url = "https://jakarta.ee/", Minus = 0, Plus = 0 },
                    new WSref { Description = "JavaScript", Url = "https://ecma-international.org/", Minus = 0, Plus = 0 }
                };
            context.WSRefs.AddRange(refs);
            context.SaveChanges();

            var comments = new List<Comment>();
            foreach (var wsRef in refs)
            {
                comments.Add(new Comment { WSrefId = wsRef.Id, Stamp = DateTime.Now, Commtext = $"{wsRef.Id}-Comment1" });
                comments.Add(new Comment { WSrefId = wsRef.Id, Stamp = DateTime.Now, Commtext = $"{wsRef.Id}-Comment2" });
            }
            context.Comments.AddRange(comments);
            context.SaveChanges();
        }
    }
}