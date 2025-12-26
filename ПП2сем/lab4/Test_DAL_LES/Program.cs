using DAL_LES;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using static Azure.Core.HttpHeader;
public class Program
{
    private static void Main(string[] args)
    {
        using (IRepository repo = new Repository())
        {
            Console.WriteLine("test_DAL_LES");

            Celebrity celeb1 = new Celebrity()
            {
                FullName = "Исаак Ньютон",
                Nationality = "Англичанин",
                ReqPhotoPath = "https://obzor.lt/resize/images/news/6/2022_12_27/image2.jpg"
            };
            repo.AddCelebrity(celeb1);

            Console.WriteLine($"\nДобавлена знаменитость: {celeb1.FullName}");

            Celebrity celeb2 = new Celebrity()
            {
                FullName = "Альберт Эйнштейн",
                Nationality = "Немец",
                ReqPhotoPath = "https://avatars.mds.yandex.net/get-kinopoisk-image/1900788/53659fd9-45da-4eb6-b732-225c6e3ea1ac/1920x"
            };
            repo.AddCelebrity(celeb2);

            Console.WriteLine($"Добавлена знаменитость: {celeb2.FullName}");

            Lifeevent lifeevent1 = new Lifeevent()
            {
                CelebrityId = 1,
                Date = new DateTime(1687),
                Description = "Открыл закон всемирного тяготения",
                ReqPhotoPath = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSh5QgyAv83tHqgPRTDRS-5XJFrzg3j_rMIJA&s"
            };
            repo.AddLifeevent(lifeevent1);

            Console.WriteLine($"Добавлено событие: {lifeevent1.Description}");

            Lifeevent lifeevent2 = new Lifeevent()
            {
                CelebrityId = 2,
                Date = new DateTime(1915),
                Description = "Открыл теорию относительности",
                ReqPhotoPath = "https://avatars.dzeninfra.ru/get-zen_doc/271828/pub_66d1c8f6cc3ba7690e9af9f4_66df8b29d2f1924f11e54e99/scale_1200"
            };
            repo.AddLifeevent(lifeevent2);

            Console.WriteLine($"Добавлено событие: {lifeevent2.Description}");

            Console.WriteLine("\nСписок всех знаменитостей");
            List<Celebrity> celebList = repo.GetAllCelebrities();
            foreach (var celeb in celebList)
            {
                Console.WriteLine($"id: {celeb.Id}. name: {celeb.FullName}. nationality: {celeb.Nationality}");
            }

            int celebId = celebList.First().Id;
            Console.WriteLine("\nЗнаменитость по ее Id");
            Celebrity? findCeleb = repo.GetCelebrityById(celebId);
            Console.WriteLine($"Знаменитость по ее Id. Id: {celebId}. Имя: {findCeleb.FullName}");

            Console.WriteLine("\nСписок всех событий");
            List<Lifeevent> eventList = repo.GetAllLifeevents();
            foreach (var ev in eventList)
            {
                Console.WriteLine($"id: {ev.Id}. date: {ev.Date.ToShortDateString()}. description: {ev.Description}.");
            }

            int eventId = eventList.First().Id;
            Console.WriteLine("\nСобытие по его Id");
            Lifeevent? findEvent = repo.GetLifeeventById(eventId);
            Console.WriteLine($"Соыбтие по его Id. Id: {findEvent.Id}. description: {findEvent.Description}.");

            Console.WriteLine("\nОбновление знаменитости");
            Celebrity updCeleb = new Celebrity()
            {
                FullName = "Isaak Newton",
                Nationality = "Англичанин",
                ReqPhotoPath = "https://obzor.lt/resize/images/news/6/2022_12_27/image2.jpg"
            };

            Console.WriteLine("\nОбновление события");
            Lifeevent updEvent = new Lifeevent()
            {
                CelebrityId = 1,
                Date = new DateTime(1688),
                Description = "Открыл закон всемирного тяготения",
                ReqPhotoPath = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSh5QgyAv83tHqgPRTDRS-5XJFrzg3j_rMIJA&s"
            };

            Console.WriteLine("\nУдалние знаменитости");
            repo.DelCelebrity(celebId);
            Console.WriteLine("Знаменитость удалена");

            Console.WriteLine("\nУдалние события");
            repo.DelLifeevent(eventId);
            Console.WriteLine("Событие удалено");

            Console.WriteLine("\nОбновленный список всех знаменитостей");
            List<Celebrity> newCelebList = repo.GetAllCelebrities();
            foreach (var celeb in newCelebList)
            {
                Console.WriteLine($"id: {celeb.Id}. name: {celeb.FullName}. nationality: {celeb.Nationality}");
            }

            Console.WriteLine("\nОбновленный список всех событий");
            List<Lifeevent> newEventList = repo.GetAllLifeevents();
            foreach (var ev in newEventList)
            {
                Console.WriteLine($"id: {ev.Id}. date: {ev.Date.ToShortDateString()}. description: {ev.Description}.");
            }
        }
    }
}