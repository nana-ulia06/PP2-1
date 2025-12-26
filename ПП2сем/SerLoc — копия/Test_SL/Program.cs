
using DAL_LES;
using ServiceLocator;


namespace Test_SL_LES
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестирование через TransientLocator ===");

            // Регистрация Transient-сервисов
            TransientLocator.Register<IRepository>(() => new Repository());
            TransientLocator.Register<ICelebrity>(() => new Repository());
            TransientLocator.Register<ILifeevent>(() => new Repository());
            TransientLocator.Register<ICommon<Celebrity, Lifeevent>>(() => new Repository());

            ClearTestData();

            TestRepositoryOperations();
            TestCelebrityInterface();
            TestLifeeventInterface();

            // Проверка Transient — каждый Resolve возвращает новый объект
            var repoA = TransientLocator.Resolve<IRepository>();
            var repoB = TransientLocator.Resolve<IRepository>();
            Console.WriteLine($"\nTransient работают корректно? {(repoA != repoB ? "Да" : "Нет")}");

            Console.WriteLine("\n=== Тест завершён ===");
            Console.ReadKey();
        }

        static void ClearTestData()
        {
            var repo = TransientLocator.Resolve<IRepository>();
            foreach (var e in repo.GetAllLifeevents())
                repo.DelLifeevent(e.Id);

            foreach (var c in repo.GetAllCelebrities())
                repo.DelCelebrity(c.Id);
        }

        static void TestRepositoryOperations()
        {
            Console.WriteLine("\n=== ОСНОВНЫЕ ОПЕРАЦИИ ===");

            var repo = TransientLocator.Resolve<IRepository>();

            Console.WriteLine("\n[Тест] Поиск знаменитости по несуществующему событию:");
            var celeb = repo.GetCelebrityByLifeeventId(999);
            Console.WriteLine(celeb == null ? "Ожидаемый результат: не найдено" : "ОШИБКА: Найдена знаменитость!");

            Console.WriteLine("\n[Тест] Добавление Nikola Tesla:");
            var tesla = new Celebrity
            {
                FullName = "Nikola Tesla",
                Nationality = "Serbian-American",
                ReqPhotoPath = "tesla.jpg"
            };
            Console.WriteLine($"Результат: {repo.AddCelebrity(tesla)}");

            Console.WriteLine("\n[Тест] Попытка добавить знаменитость без Nationality:");
            try
            {
                var result = repo.AddCelebrity(new Celebrity
                {
                    FullName = "Invalid Celebrity",
                    ReqPhotoPath = "invalid.jpg"
                });
                Console.WriteLine($"ОШИБКА: Добавление прошло ({result})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ожидаемая ошибка: {ex.Message}");
            }
        }

        static void TestCelebrityInterface()
        {
            Console.WriteLine("\n=== ТЕСТ ICelebrity ===");

            var repo = TransientLocator.Resolve<ICelebrity>();

            var celebs = new[]
            {
                new Celebrity { FullName = "Alan Turing", Nationality = "UK", ReqPhotoPath = "turing.jpg" },
                new Celebrity { FullName = "Grace Hopper", Nationality = "US", ReqPhotoPath = "hopper.jpg" }
            };

            foreach (var c in celebs)
            {
                Console.WriteLine($"Добавление {c.FullName}: {repo.AddCelebrity(c)}");
            }

            Console.WriteLine("\nСписок знаменитостей:");
            foreach (var c in repo.GetAllCelebrities())
            {
                Console.WriteLine(PrintCelebrity(c));
            }
        }

        static void TestLifeeventInterface()
        {
            Console.WriteLine("\n=== ТЕСТ ILifeevent ===");

            var repoCeleb = TransientLocator.Resolve<ICelebrity>();
            var celeb = new Celebrity
            {
                FullName = "Event Tester",
                Nationality = "Test",
                ReqPhotoPath = "tester.jpg"
            };
            repoCeleb.AddCelebrity(celeb);

            var repoEvent = TransientLocator.Resolve<ILifeevent>();
            var lifeevent = new Lifeevent
            {
                CelebrityId = celeb.Id,
                Date = DateTime.Now,
                Description = "Первое событие",
                ReqPhotoPath = "event.jpg"
            };

            Console.WriteLine($"Добавление события: {repoEvent.AddLifeevent(lifeevent)}");

            Console.WriteLine("\nСписок событий:");
            foreach (var e in repoEvent.GetAllLifeevents())
            {
                Console.WriteLine($"ID: {e.Id}, Знаменитость: {e.CelebrityId}, Дата: {e.Date.ToShortDateString()}, Описание: {e.Description}");
            }

            var repoCommon = TransientLocator.Resolve<ICommon<Celebrity, Lifeevent>>();
            var events = repoCommon.GetLifeeventsByCelebrityId(celeb.Id);

            Console.WriteLine($"\nСобытия для {celeb.FullName}:");
            foreach (var e in events)
            {
                Console.WriteLine($"ID: {e.Id}, Описание: {e.Description}");
            }
        }

        static string PrintCelebrity(Celebrity c)
        {
            return $"{c.Id}: {c.FullName} ({c.Nationality}) [{c.ReqPhotoPath}]";
        }
    }
}
