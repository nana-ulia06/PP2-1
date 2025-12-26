namespace DAL_LES
{
    public interface ICacheCelebrities
    {
        List<Celebrity> GetCachedCelebrities();
    }
    public class CacheCelebrities : ICacheCelebrities, IDisposable
    {
        public readonly IRepository repo;
        public List<Celebrity> cachedCelebs;
        public DateTime lastUpd;
        private readonly TimeSpan cachedLifetime;

        public CacheCelebrities(IRepository _repo, TimeSpan _cachedLifetime)
        {
            repo = _repo;
            cachedLifetime = _cachedLifetime;
            cachedCelebs = new List<Celebrity>();
            lastUpd = DateTime.MinValue;
        }
        public List<Celebrity> GetCachedCelebrities()
        {
            if (DateTime.Now - lastUpd > cachedLifetime)
            {
                Console.WriteLine("кэш обновлен");
                cachedCelebs = repo.GetAllCelebrities();
                lastUpd = DateTime.Now;
            }
            else
            {
                Console.WriteLine("используется текущий кэш");
            }
            return cachedCelebs;
        }
        public void Dispose()
        {
            repo.Dispose();
        }
    }
}
