using System;
using ServiceLocator;

namespace ServiceLocator
{
    public interface ITransientService
    {
        Guid Id { get; }
    }

    public interface ISingletonService
    {
        Guid Id { get; }
    }

    public interface IScopedService
    {
        Guid Id { get; }
    }

    public class TransientService : ITransientService
    {
        public Guid Id { get; } = Guid.NewGuid();
    }

    public class SingletonService : ISingletonService
    {
        public Guid Id { get; } = Guid.NewGuid();
    }

    public class ScopedService : IScopedService, IDisposable
    {
        public Guid Id { get; } = Guid.NewGuid();

        public void Dispose()
        {
            Console.WriteLine($"ScopedService {Id} disposed");
        }
    }

    class Program
    {
        static void Main()
        {
            // Регистрация сервисов
            TransientLocator.Register<ITransientService>(() => new TransientService());
            SingletonLocator.Register<ISingletonService>(new SingletonService());
            var scopeFactory = ScopeLocator.CreateServiceScopeFactory();
            ScopeLocator.Register<IScopedService>(() => new ScopedService());

            Console.WriteLine("Testing Transient:");
            ITransientService transient1 = TransientLocator.Resolve<ITransientService>();
            ITransientService transient2 = TransientLocator.Resolve<ITransientService>();
            Console.WriteLine($"Transient instances same: {object.ReferenceEquals(transient1, transient2)}");
            Console.WriteLine($"Transient1 ID: {transient1.Id}");
            Console.WriteLine($"Transient2 ID: {transient2.Id}");

            Console.WriteLine("\nTesting Singleton:");
            ISingletonService singleton1 = SingletonLocator.Resolve<ISingletonService>();
            ISingletonService singleton2 = SingletonLocator.Resolve<ISingletonService>();
            Console.WriteLine($"Singleton instances same: {object.ReferenceEquals(singleton1, singleton2)}");
            Console.WriteLine($"Singleton ID: {singleton1.Id}");

            Console.WriteLine("\nTesting Scoped:");
            using (var scope1 = scopeFactory.CreateScope())
            {
                IScopedService scoped1 = (IScopedService)scope1.ServiceProvider.GetService(typeof(IScopedService));
                IScopedService scoped2 = (IScopedService)scope1.ServiceProvider.GetService(typeof(IScopedService));
                Console.WriteLine($"Scoped instances same in same scope: {object.ReferenceEquals(scoped1, scoped2)}");
                Console.WriteLine($"Scoped1 ID: {scoped1.Id}");
            }

            using (var scope2 = scopeFactory.CreateScope())
            {
                IScopedService scoped3 = (IScopedService)scope2.ServiceProvider.GetService(typeof(IScopedService));
                IScopedService scoped4 = (IScopedService)scope2.ServiceProvider.GetService(typeof(IScopedService));
                Console.WriteLine($"Scoped instances same in different scope: {object.ReferenceEquals(scoped3, scoped4)}");
                Console.WriteLine($"Scoped3 ID: {scoped3.Id}");
            }

            // Очистка (для демонстрации)
            SingletonLocator.Reset();
            TransientLocator.Reset();
        }
    }
}