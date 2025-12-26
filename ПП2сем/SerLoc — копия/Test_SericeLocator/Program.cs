
using ServiceLocator;
namespace Test_ServiceLocator
{
    // Тестовые сервисы
    public class MySingleton : ISingletonService
    {
        public Guid Id { get; } = Guid.NewGuid();
    }

    public class MyTransient : ITransientService
    {
        public Guid Id { get; } = Guid.NewGuid();
    }

    public class MyScoped : IScopedService
    {
        public Guid Id { get; } = Guid.NewGuid();
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестирование ServiceLocator ===");

            // 1. Регистрация сервисов
            SingletonLocator.Register<ISingletonService>(new MySingleton());
            TransientLocator.Register<ITransientService>(() => new MyTransient());
            ScopeLocator.Register<IScopedService>(() => new MyScoped());

            // 2. Тест Singleton
            TestSingleton();

            // 3. Тест Transient
            TestTransient();

            // 4. Тест Scoped
            TestScoped();

            Console.WriteLine("\nВсе тесты завершены!");
            Console.ReadKey();
        }

        static void TestSingleton()
        {
            Console.WriteLine("\n--- Тестирование Singleton ---");

            var s1 = SingletonLocator.Resolve<ISingletonService>();
            var s2 = SingletonLocator.Resolve<ISingletonService>();

            Console.WriteLine($"s1 ID: {((MySingleton)s1).Id}");
            Console.WriteLine($"s2 ID: {((MySingleton)s2).Id}");
            Console.WriteLine($"Один и тот же экземпляр: {s1 == s2}");
        }

        static void TestTransient()
        {
            Console.WriteLine("\n--- Тестирование Transient ---");

            var t1 = TransientLocator.Resolve<ITransientService>();
            var t2 = TransientLocator.Resolve<ITransientService>();

            Console.WriteLine($"t1 ID: {((MyTransient)t1).Id}");
            Console.WriteLine($"t2 ID: {((MyTransient)t2).Id}");
            Console.WriteLine($"Один и тот же экземпляр: {t1 == t2}");
        }

        static void TestScoped()
        {
            Console.WriteLine("\n--- Тестирование Scoped ---");

            var factory = ScopeLocator.CreateServiceScopeFactory();

            // Scope 1
            Console.WriteLine("\nScope 1:");
            using (var scope1 = factory.CreateScope())
            {
                var sc1 = scope1.ServiceProvider.GetService(typeof(IScopedService));
                var sc2 = scope1.ServiceProvider.GetService(typeof(IScopedService));

                Console.WriteLine($"sc1 ID: {((MyScoped)sc1).Id}");
                Console.WriteLine($"sc2 ID: {((MyScoped)sc2).Id}");
                Console.WriteLine($"Один и тот же экземпляр: {sc1 == sc2}");
            }

            // Scope 2
            Console.WriteLine("\nScope 2:");
            using (var scope2 = factory.CreateScope())
            {
                var sc3 = scope2.ServiceProvider.GetService(typeof(IScopedService));
                Console.WriteLine($"sc3 ID: {((MyScoped)sc3).Id}");
            }
        }
    }
}