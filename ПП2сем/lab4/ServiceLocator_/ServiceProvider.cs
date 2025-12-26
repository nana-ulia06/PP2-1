using System.Diagnostics.Metrics;

public class ServiceProvider : IServiceProvider
{
    //private readonly Dictionary<Type, Func<IServiceProvider, object>> _services;
    //private readonly Dictionary<Type, object> _scoped;
    private Dictionary<Type, Func<object>> services;
    private Dictionary<Type, object> scoped;

    /*public ServiceProvider(Dictionary<Type, Func<IServiceProvider, object>> services,
        Dictionary<Type, object> scoped)
    {
        _services = services;
        _scoped = scoped;
    }*/

    public ServiceProvider(Dictionary<Type, Func<object>> services, Dictionary<Type, object> scoped)
    {
        this.services = services;
        this.scoped = scoped;
    }

    public object? GetService(Type serviceType)
    {
        object? obj = this.scoped.GetValueOrDefault(serviceType); //получаем уже существующий объект из области
        if (obj == null) //создаем новый
        {
            obj = this.scoped[serviceType] = this.services[serviceType](); //сохраняем
        }
        return obj;
    }
    public object? GetService<T>() where T : class
    {
        object? obj = GetService(typeof(T)); //получаем сервис по типу
        return obj == null ? null : (T)obj; // если налл - приводим к типу Т
    }
}