using GREPO;

namespace DAL12_JSONXG
{
    public class Init
    {
        public static void Execute()
        {
            using var repo = new Repository();
            if (repo.getAllComment().Count == 0)
            {
                repo.addWSRef(new WSref() { Description = "Oracle, DMBS, PL/SQL", Url = @"https://www.oracle.com", Minus = 1, Plus = 3 });
                repo.addComment(new Comment() { WSrefId = 1, Commtext = "very useful link", Stamp = DateTime.Now });
                repo.addComment(new Comment() { WSrefId = 1, Commtext = "very useful link2", Stamp = DateTime.Now });
                repo.addWSRef(new WSref() { Description = "Java, Jakarta, Java SE, J2EE", Url = @"https://jakarta.ee/", Minus = 2, Plus = 5 });
                repo.addComment(new Comment() { WSrefId = 2, Commtext = "deprecated information", Stamp = DateTime.Now });
            }
        }
    }
}
