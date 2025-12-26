

    
    namespace ServiceLocator
{
        public interface IServiceProvider // Интерфейс, который предоставляет нужный сервис по его типу
    {
            object? GetService(Type serviceType);
        }

        public interface IServiceScope : IDisposable// Интерфейс для области видимости
    {
            IServiceProvider ServiceProvider { get; }
        }

        public interface IServiceScopeFactory // Интерфейс для фабрики, которая может создавать новые области
    {
            IServiceScope CreateScope();
        }
    }
      