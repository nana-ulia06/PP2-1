using Microsoft.Extensions.DependencyInjection;

public static class ScopeLocator
{
    /*private static readonly Dictionary<Type, Func<IServiceProvider, object>> services = new();
    public static void Register<T>(Func<IServiceProvider, T> resolver) where T : class
    {
        services[typeof(T)] = sp => resolver(sp);
    }*/
    private static readonly Dictionary<Type, Func<object>> services = new();
    public static void Register<T>(Func<T> resolver) where T : class
    {
        services[typeof(T)] = resolver; // добавляем в словарь функцию
    }
    public static IServiceScopeFactory CreateServiceScopeFactory()
    {
        return new ServiceScopeFactory(services);
    }
}