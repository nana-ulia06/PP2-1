using System.Collections.Concurrent;

namespace ServiceLocator
{
   

    public static class SingletonLocator
    {
        private static readonly ConcurrentDictionary<Type, object> _services = new();  // Словарь для хранения сервисов

        public static void Register<T>(T service) where T : class // Метод регистрации: сохраняем объект как singleton-сервис
        {
            _services[typeof(T)] = service;
        }

        public static T Resolve<T>() where T : class // Метод получения сервиса: возвращает объект по типу
        {
            if (_services.TryGetValue(typeof(T), out var service))
            {
                return (T)service;
            }
            throw new InvalidOperationException($"Сервис {typeof(T)} не зарегистрирован");
        }

        public static void Reset()
        {
            _services.Clear();
        }
    }
}
