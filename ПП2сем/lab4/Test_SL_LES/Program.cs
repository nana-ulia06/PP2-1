using DAL_LES;
using ServiceLocator_;
using CashCelebrities_;
public class Program
{
    private static void Main(string[] args)
    {
        var locator = new ServiceLocator();
        locator.Register<Celebrity, Celebrity>(ServiceLifetime.Transient);
        locator.Register<Lifeevent, Lifeevent>(ServiceLifetime.Transient);
        locator.Register<IRepository, DAL_LES_DbContext>(ServiceLifetime.Transient);

        var scope = locator.CreateScope();
        var celebService = scope.Resolve<Celebrity>();
        var lifeeventService = scope.Resolve<Lifeevent>();

        var celeb2 = new Celebrity 
        { 
            FullName = "Альберт Эйнштейн",
            Nationality = "Немец" 
        };
        celebService.AddCelebrity(celeb2);
        Console.WriteLine("Добавлена знаменитость: " + celeb2.FullName);

        var lifeevent2 = new Lifeevent 
        { 
            CelebrityId = celeb2.Id,
            Date = new DateTime(1905),
            Description = "Разработал теорию относительности" 
        };
        lifeeventService.AddLifeevent(lifeevent2);
        Console.WriteLine("Добавлено событие: " + lifeevent2.Description);

        /*locator.Register<ICashCelebrities, CashCelebrities>(ServiceLifetime.Scoped);

        var scope1 = locator.CreateScope();
        var cashService = scope1.Resolve<ICashCelebrities>();
        var list1 = cashService.GetCashedCelebrities();
        Console.WriteLine("Знаменитости в кэше: " + list1.Count);*/
    }
}