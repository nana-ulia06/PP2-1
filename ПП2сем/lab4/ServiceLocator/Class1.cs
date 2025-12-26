using System;
using System.Collections.Generic;
using System.ComponentModel.Design;

namespace ServiceLocator_
{
    public enum ServiceLifetime
    {
        Singleton, //один и тот же объект
        Scoped, //олин объект на всю область
        Transient //каждый раз новый объект
    }
    public interface IServiceLocator //регистрация и получение сервисов
    {
        void Register<TService, TImplementation>(ServiceLifetime lifetime);
        TService Resolve<TService>();
        IServiceScope CreateScope();
    }
    public interface IServiceScope : IDisposable { TService Resolve<TService>(); }
    public class ServiceLocator : IServiceLocator, IServiceScope
    {
        private readonly Dictionary<Type, (Type Implementation, ServiceLifetime Lifetime)> _registrations = new(); // ключ - интерфейс, базовый класс, значение - кортеж с типом реализации и временем жизни
        private readonly Dictionary<Type, object> _singleton = new();
        private readonly Dictionary<Type, object> _scopedInstances;

        public ServiceLocator() => _scopedInstances = new(); // создание словара скоупд
        private ServiceLocator(Dictionary<Type, (Type, ServiceLifetime)> registrations)
        {
            _registrations = registrations;
            _scopedInstances = new();
        } // своя область скоупд для зарегестрированных типов
        public void Register<TService, TImplementation>(ServiceLifetime lifetime)
        {
            _registrations[typeof(TService)] = (typeof(TImplementation), lifetime);
        }
        public TService Resolve<TService>()
        {
            return (TService)Resolve(typeof(TService)); // можем вызывать обобщение
        }
        private object Resolve(Type serviceType) // проверка зарегестрирован ли сервис
        {
            if (!_registrations.ContainsKey(serviceType))
            {
                throw new InvalidOperationException($"нет сервиса с таким названием: {serviceType.Name}");
            }

            var (implementationType, lifetime) = _registrations[serviceType]; // получаем реализацию и время жизни из _регистр
            return lifetime switch
            {
                ServiceLifetime.Singleton => _singleton.TryGetValue(serviceType, out var singleton) ? singleton :
                _singleton[serviceType] = Activator.CreateInstance(implementationType), // если есть объект - возвращаемся, если нет - создаем, сохраняем в синглтон и возвращаем

                ServiceLifetime.Scoped => _scopedInstances.TryGetValue(serviceType, out var scoped) ? scoped :
                _scopedInstances[serviceType] = Activator.CreateInstance(implementationType), // аналогично с предыдущим

                ServiceLifetime.Transient => Activator.CreateInstance(implementationType), // всегда возвращает новый объект
            };
        }
        public IServiceScope CreateScope() => new ServiceLocator(_registrations);
        public void Dispose() => _scopedInstances.Clear();
    }
}
