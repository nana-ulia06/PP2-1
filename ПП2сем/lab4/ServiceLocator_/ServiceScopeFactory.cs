using Microsoft.Extensions.DependencyInjection;
public class ServiceScopeFactory : IServiceScopeFactory
{
    /*private readonly Dictionary<Type, Func<IServiceProvider, object>> _services;
    public ServiceScopeFactory(Dictionary<Type, Func<IServiceProvider, object>> services)
    {
        _services = services;
    }*/
    private readonly Dictionary<Type, Func<object>> _services;
    public ServiceScopeFactory(Dictionary<Type, Func<object>> services)
    {
        this._services = services;
    }
    public IServiceScope CreateScope()
    {
        return new ServiceScope(this._services);
    }
}