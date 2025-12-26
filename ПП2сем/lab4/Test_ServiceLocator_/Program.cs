using ServiceLocator_;
using Microsoft.Extensions.DependencyInjection;
public interface IService : IDisposable
{
    Guid Id { get; } // глобальный уникальный идентификатор сервиса !!!
}
public class Service : IService
{
    public Guid Id { get; } = Guid.NewGuid(); // генерируем гуид при создании объекта
    public static IService Create()
    {
        return new Service();
    }
    public void Dispose() { }
}
public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Transient Test: ");
        TestTransient();

        Console.WriteLine("Singleton Test: ");
        TestSingleton();

        Console.WriteLine("Scoped Test: ");
        TestScoped();
    }
    static void TestTransient()
    {
        TransientLocator.Register<IService>(() => Service.Create());

        using (IService service1 = TransientLocator.Resolve<IService>())
        {
            Console.WriteLine($"service id = {service1.Id}");
        }
        using (IService service2 = TransientLocator.Resolve<IService>())
        {
            Console.WriteLine($"service id = {service2.Id}");
        }
        Console.WriteLine();
    }
    static void TestSingleton()
    {
        SingletonLocator.Register<IService>(Service.Create());

        using (IService service1 = SingletonLocator.Resolve<IService>())
        {
            Console.WriteLine($"service id = {service1.Id}");
        }
        using (IService service2 = SingletonLocator.Resolve<IService>())
        {
            Console.WriteLine($"service id = {service2.Id}");
        }
        Console.WriteLine();
    }

    static void TestScoped()
    {
        ScopeLocator.Register<IService>(() => new Service());

        Microsoft.Extensions.DependencyInjection.IServiceScopeFactory scopefactory = ScopeLocator.CreateServiceScopeFactory();

        using (Microsoft.Extensions.DependencyInjection.IServiceScope scope1 = scopefactory.CreateScope())
        {
            IService service1 = scope1.ServiceProvider.GetService<IService>();
            IService service2 = scope1.ServiceProvider.GetService<IService>();
            Console.WriteLine($"scope1 - service1 = {service1.Id}");
            Console.WriteLine($"scope1 - service2 {service2.Id}");
        }
        using (Microsoft.Extensions.DependencyInjection.IServiceScope scope2 = scopefactory.CreateScope())
        {
            IService service3 = scope2.ServiceProvider.GetService<IService>();
            Console.WriteLine($"scope2 - service3 = {service3.Id}");
        }
    }
}