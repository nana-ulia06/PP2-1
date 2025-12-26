using ServiceLocator_;
public interface ITestService { Guid Id { get; } }
public class TestService : ITestService { public Guid Id { get; } = Guid.NewGuid(); } //создали гьюд для отслеживания одинаковых и разных экземпляров
public class Program
{
    private static void Main(string[] args)
    {
        var locator = new ServiceLocator();

        locator.Register<ITestService, TestService>(ServiceLifetime.Singleton);
        var singleton1 = locator.Resolve<ITestService>();
        var singleton2 = locator.Resolve<ITestService>();
        Console.WriteLine($"Singleton: {singleton1.Id} == {singleton2.Id}");

        locator.Register<ITestService, TestService>(ServiceLifetime.Transient);
        var transient1 = locator.Resolve<ITestService>();
        var transient2 = locator.Resolve<ITestService>();
        Console.WriteLine($"Transient: {transient1.Id} != {transient2.Id}");

        locator.Register<ITestService, TestService>(ServiceLifetime.Scoped);
        using var scope = locator.CreateScope();
        var scoped1 = scope.Resolve<ITestService>();
        var scoped2 = scope.Resolve<ITestService>();
        Console.WriteLine($"Scoped: {scoped1.Id} == {scoped2.Id}");

        using var anotherScope = locator.CreateScope();
        var scoped3 = anotherScope.Resolve<ITestService>();
        Console.WriteLine($"Scoped in another scope: {scoped3.Id} != {scoped1.Id}");
    }
}