using DAL_LES;
using System;
using System.Linq;

namespace Test_DAL_LES
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ТЕСТИРОВАНИЕ РЕПОЗИТОРИЯ ===");

            // Очистка тестовых данных перед началом
            ClearTestData();

            TestRepositoryOperations();
            TestCelebrityInterface();
            TestLifeeventInterface();

            Console.WriteLine("\n=== ТЕСТ ЗАВЕРШЁН ===");
            Console.ReadKey();
        }

        static void ClearTestData()
        {
            using (var repo = new Repository())
            {
                foreach (var e in repo.GetAllLifeevents())
                    repo.DelLifeevent(e.Id);

                foreach (var c in repo.GetAllCelebrities())
                    repo.DelCelebrity(c.Id);
            }
        }

        static void TestRepositoryOperations()
        {
            Console.WriteLine("\n=== ОСНОВНЫЕ ОПЕРАЦИИ ===");

            using (var repo = new Repository())
            {
                // Тест 1: Поиск несуществующего события
                Console.WriteLine("\n[Тест] Поиск знаменитости по несуществующему событию:");
                var celeb = repo.GetCelebrityByLifeeventId(999);
                Console.WriteLine(celeb == null ? "Ожидаемый результат: не найдено" : "ОШИБКА: Найдена знаменитость!");

                // Тест 2: Добавление корректной знаменитости
                Console.WriteLine("\n[Тест] Добавление Nikola Tesla:");
                var tesla = new Celebrity
                {
                    FullName = "Nikola Tesla",
                    Nationality = "Serbian-American",
                    ReqPhotoPath = "tesla.jpg"
                };
                Console.WriteLine($"Результат: {repo.AddCelebrity(tesla)}");

                // Тест 3: Добавление знаменитости без национальности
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
        }

        static void TestCelebrityInterface()
        {
            Console.WriteLine("\n=== ТЕСТ ICelebrity ===");

            using (var repo = new Repository())
            {
                // Добавляем тестовые данные
                var celebs = new[]
                {
                    new Celebrity { FullName = "Edgar Codd", Nationality = "US", ReqPhotoPath = "codd.jpg" },
                    new Celebrity { FullName = "Donald Knuth", Nationality = "XX", ReqPhotoPath = "knuth.jpg" }
                };

                foreach (var c in celebs)
                {
                    Console.WriteLine($"Добавление {c.FullName}: {repo.AddCelebrity(c)}");
                }

                // Выводим всех знаменитостей
                Console.WriteLine("\nСписок знаменитостей:");
                foreach (var c in repo.GetAllCelebrities())
                {
                    Console.WriteLine(PrintCelebrity(c));
                }
            }
        }

        static void TestLifeeventInterface()
        {
            Console.WriteLine("\n=== ТЕСТ ILifeevent ===");

            using (var repo = new Repository())
            {
                // Сначала создаём знаменитость
                var celeb = new Celebrity
                {
                    FullName = "Test Celebrity",
                    Nationality = "Test",
                    ReqPhotoPath = "test.jpg"
                };
                repo.AddCelebrity(celeb);

                // Добавляем событие
                var lifeevent = new Lifeevent
                {
                    CelebrityId = celeb.Id,
                    Date = DateTime.Now,
                    Description = "Тестовое событие",
                    ReqPhotoPath = "event.jpg"
                };

                Console.WriteLine($"Добавление события: {repo.AddLifeevent(lifeevent)}");

                // Выводим все события
                Console.WriteLine("\nСписок событий:");
                foreach (var e in repo.GetAllLifeevents())
                {
                    Console.WriteLine($"ID: {e.Id}, Знаменитость: {e.CelebrityId}, Дата: {e.Date.ToShortDateString()}, Описание: {e.Description}");
                }
            }
        }

        static string PrintCelebrity(Celebrity c)
        {
            return $"{c.Id}: {c.FullName} ({c.Nationality}) [{c.ReqPhotoPath}]";
        }
    }
}