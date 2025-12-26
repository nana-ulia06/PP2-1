using ServiceLocator_;
using DAL_LES;

namespace CashCelebrities_
{
    public interface ICashCelebrities 
    { 
        List<Celebrity> GetCashedCelebrities(); 
    }
    public class CashCelebrities : ICashCelebrities
    {
        private List<Celebrity> _cache = new();
        private DateTime _lastUpdated = DateTime.MinValue;
        private readonly TimeSpan _updateInterval;
        private readonly Celebrity _celebrityRepo;
        public CashCelebrities() { }
        public CashCelebrities(Celebrity celebrityRepo, TimeSpan updateInterval)
        {
            _celebrityRepo = celebrityRepo;
            _updateInterval = updateInterval;
            RefreshCache(); // первичная загрузка
        }
        public List<Celebrity> GetCashedCelebrities()
        {
            if (_celebrityRepo == null)
                throw new InvalidOperationException("ICelebrity не передан. Используй конструктор с параметрами.");

            if (DateTime.Now - _lastUpdated > _updateInterval)
            {
                RefreshCache();
            }
            return _cache;
        }
        private void RefreshCache()
        {
            _cache = _celebrityRepo.GetAllCelebrities();
            _lastUpdated = DateTime.Now;
        }
    }
}