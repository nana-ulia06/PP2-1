using DAL_LES;
using ServiceLocator_;
using Microsoft.Extensions.DependencyInjection;
public class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("test SL_LES");

        int celebId;

        TransientLocator.Register<IRepository>(() => new Repository());

        TransientLocator.Register<ICelebrity>(() => new Repository());
        using (ICelebrity celebService = TransientLocator.Resolve<ICelebrity>())
        {
            Console.WriteLine("Добавление знаменитости");

            Celebrity newCeleb = new Celebrity()
            {
                FullName = "isaak newton",
                Nationality = "english",
                ReqPhotoPath = "https://obzor.lt/resize/images/news/6/2022_12_27/image2.jpg"
            };
            celebService.AddCelebrity(newCeleb);

            List<Celebrity> celebs = celebService.GetAllCelebrities();
            foreach (Celebrity celeb in celebs)
            {
                Console.WriteLine($"celebrity: {celeb.Id}, {celeb.FullName}, {celeb.Nationality}");
            }

            celebId = celebs.First().Id;

            Celebrity findceleb = celebService.GetCelebrityById(celebId);
            Console.WriteLine($"знаменитость по айди: {findceleb.FullName}");
        }

        TransientLocator.Register<ILifeevent>(() => new Repository());
        using (ILifeevent eventService = TransientLocator.Resolve<ILifeevent>())
        {
            Console.WriteLine("Добавление события");

            Lifeevent newEvent = new Lifeevent()
            {
                CelebrityId = celebId,
                Date = DateTime.Now,
                Description = "test",
                ReqPhotoPath = "https://obzor.lt/resize/images/news/6/2022_12_27/image2.jpg"
            };
            eventService.AddLifeevent(newEvent);
        }

        TransientLocator.Register<ICommon>(() => new Repository());
        using (ICommon commonService = TransientLocator.Resolve<ICommon>())
        {
            Console.WriteLine("ICommon");

            List<Lifeevent> events = commonService.GetLifeeventsByCelebrityId(2);
            foreach (Lifeevent e in events)
            {
                Console.WriteLine($"ByCelebrityId {e.Description}");
            }

            Celebrity celebrity = commonService.GetCelebrityByLifeeventId(2);
            Console.WriteLine($"ByEventId Событие принадлежит: {celebrity.FullName}");
        }

        ScopeLocator.Register<IRepository>(sp => new Repository());
        ScopeLocator.Register<ICacheCelebrities>(sp =>
        {
            IRepository repo = sp.GetService<IRepository>();
            return new CacheCelebrities(repo, TimeSpan.FromSeconds(2));
        });

        Microsoft.Extensions.DependencyInjection.IServiceScopeFactory scopeFactory = ScopeLocator.CreateServiceScopeFactory();

        Console.WriteLine("\n scope1");
        using (Microsoft.Extensions.DependencyInjection.IServiceScope scope1 = scopeFactory.CreateScope())
        {
            ICacheCelebrities cache1 = scope1.ServiceProvider.GetService<ICacheCelebrities>();

            List<Celebrity> result = cache1.GetCachedCelebrities();
            Console.WriteLine($"count: {result.Count}");
        }

        Console.WriteLine("\n scope2");
        using (Microsoft.Extensions.DependencyInjection.IServiceScope scope2 = scopeFactory.CreateScope())
        {
            ICacheCelebrities cache2 = scope2.ServiceProvider.GetService<ICacheCelebrities>();

            List<Celebrity> result2 = cache2.GetCachedCelebrities();
            Console.WriteLine($"count: {result2.Count}");

            List<Celebrity> result3 = cache2.GetCachedCelebrities();
            Thread.Sleep(100);
            Console.WriteLine($"count: {result3.Count}");
        }
    }
}