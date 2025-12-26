using Microsoft.Extensions.DependencyInjection;
public class ServiceScope : IServiceScope
{
    private Dictionary<Type, Func<object>> services;
    private Dictionary<Type, object> _scoped;
    public IServiceProvider ServiceProvider { get; }
    /*public ServiceScope(Dictionary<Type, Func<IServiceProvider, object>> services)
    {
        ServiceProvider = new ServiceProvider(services, _scoped);
    }*/
    public ServiceScope(Dictionary<Type, Func<object>> services)
    {
        this.services = services;
        this._scoped = new Dictionary<Type, object>();
        this.ServiceProvider = new ServiceProvider(this.services, this._scoped);
    }
    public void Dispose() { this._scoped.Clear(); }
}