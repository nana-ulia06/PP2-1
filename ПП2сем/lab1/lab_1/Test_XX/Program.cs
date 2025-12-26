using REPO;
using DAL12_JSONX;
using DAL12_MSSQLX;

namespace Test_XX
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Start");
            Console.ReadLine();

            Console.WriteLine("Инициализация данных для DAL12_MSSQLX");
            InitializeDataMSSQLX();

            Console.WriteLine("Инициализация данных для DAL12_JSONX");
            InitializeDataJSONX("WSRef.json");

            Console.WriteLine("\nТестирование DAL12_MSSQLX:");
            TestRepository(DAL12_MSSQLX.Repository.Create());

            Console.WriteLine("\nТестирование DAL12_JSONX:");
            TestRepository(DAL12_JSONX.Repository.Create());

            Console.WriteLine("\nFinish");
            Console.ReadLine();
        }
        private static void TestRepository(IRepository repo)
        {
            using (repo)
            {
                // Тест получения всех WSRef
                Console.WriteLine("\nВсе WSRef:");
                repo.getAllWSRef().ForEach(wsRef =>
                {
                    Console.WriteLine($"{wsRef.Id}: {wsRef.Url}, {wsRef.Description}, {wsRef.Minus}, {wsRef.Plus}");
                });

                // Тест получения всех Comment
                Console.WriteLine("\nВсе Comment:");
                repo.getAllComment().ForEach(comment =>
                {
                    Console.WriteLine($"{comment.Id}: {comment.Commtext}, {comment.Stamp}, {comment.WSrefId}");
                });

                // Тест добавления нового WSRef
                Console.WriteLine("\nДобавление нового WSRef:");
                bool wsRefAdded = repo.addWSRef(new WSRef
                {
                    Url = "https://www.example.com",
                    Description = "Пример",
                    Minus = 0,
                    Plus = 0
                });
                Console.WriteLine($"WSRef добавлен: {wsRefAdded}");

                // Тест добавления нового Comment
                Console.WriteLine("\nДобавление нового Comment:");
                bool commentAdded = repo.addComment(new Comment
                {
                    WSrefId = 1,
                    Commtext = "Тестовый комментарий",
                    Stamp = DateTime.Now
                });
                Console.WriteLine($"Comment добавлен: {commentAdded}");
                // Тест добавления нового Comment
                Console.WriteLine("\nДобавление нового Comment ТЕСТ С НЕСУЩЕСТВУЮЩИМ WSRef :");
                commentAdded = repo.addComment(new Comment
                {
                    WSrefId = 123456,
                    Commtext = "Тестовый комментарий",
                    Stamp = DateTime.Now
                });
                Console.WriteLine($"Comment добавлен: {commentAdded}");
            }
        }

        private static void InitializeDataMSSQLX()
        {
            using var context = new DAL12_MSSQLX.MSSQLContext();
            // Проверка, есть ли уже данные
            if (!context.WSRefs.Any())
            {
                // Создание списка WSRef
                var refs = new List<WSRef>
                {
                    new WSRef { Description = "Oracle", Url = "https://www.oracle.com", Minus = 03, Plus = 0 },
                    new WSRef { Description = "Java", Url = "https://jakarta.ee/", Minus = 02, Plus = 0 },
                    new WSRef { Description = "JavaScript", Url = "https://ecma-international.org/", Minus = 1, Plus = 0 }
                };
                context.WSRefs.AddRange(refs); // Добавление в контекст
                context.SaveChanges(); // Сохранение изменений

                // Создание комментариев для каждого WSRef
                var comments = new List<Comment>();
                foreach (var wsRef in refs)
                {
                    comments.Add(new Comment { WSrefId = wsRef.Id, Stamp = DateTime.Now, Commtext = $"{wsRef.Id}-Comment1" });
                    comments.Add(new Comment { WSrefId = wsRef.Id, Stamp = DateTime.Now, Commtext = $"{wsRef.Id}-Comment2" });
                }
                context.Comments.AddRange(comments); // Добавление комментариев в контекст
                context.SaveChanges(); // Сохранение изменений
            }
        }

        private static void InitializeDataJSONX(string fileName)
        {
            using var context = DAL12_JSONX.JSONXContext.Create(fileName);
            // Проверка, есть ли уже данные
            if (!context.WSRefs.Any())
            {
                // Создание списка WSRef
                var refs = new List<WSRef>
                {
                    new WSRef { Description = "Oracle", Url = "https://www.oracle.com", Minus = 0, Plus = 0 },
                    new WSRef { Description = "Java", Url = "https://jakarta.ee/", Minus = 0, Plus = 0 },
                    new WSRef { Description = "JavaScript", Url = "https://ecma-international.org/", Minus = 0, Plus = 0 }
                };
                refs.ForEach(r => context.addWSRef(r)); // Добавление в контекст
                context.SaveChanges(); // Сохранение изменений

                // Создание комментариев для каждого WSRef
                var comments = new List<Comment>();
                foreach (var wsRef in refs)
                {
                    comments.Add(new Comment { WSrefId = wsRef.Id, Stamp = DateTime.Now, Commtext = $"{wsRef.Id}-Comment1" });
                    comments.Add(new Comment { WSrefId = wsRef.Id, Stamp = DateTime.Now, Commtext = $"{wsRef.Id}-Comment2" });
                }
                comments.ForEach(c => context.addComment(c)); // Добавление комментариев в контекст
                context.SaveChanges(); // Сохранение изменений
            }
        }
    }
}