using Microsoft.EntityFrameworkCore;
namespace DAL_LES
{
    public class Repository : IRepository
    {
        private readonly DAL_LES_DbContext _context;
        public Repository()
        {
            _context = new DAL_LES_DbContext();
            _context.Database.EnsureCreated();
        }
        public List<Celebrity> GetAllCelebrities() => _context.Celebrities.ToList();
        public Celebrity? GetCelebrityById(int Id) => _context.Celebrities.Find(Id);
        public bool AddCelebrity(Celebrity celebrity)
        {
            _context.Celebrities.Add(celebrity);
            _context.SaveChanges();
            return true;
        }
        public bool DelCelebrity(int Id)
        {
            var delCeleb = _context.Celebrities.Find(Id);
            if (delCeleb == null) return false;
            _context.Celebrities.Remove(delCeleb);
            _context.SaveChanges();
            return true;
        }
        public bool UpdCelebrity(int Id, Celebrity celebrity)
        {
            var updCeleb = _context.Celebrities.Find(Id);
            if (updCeleb == null) return false;
            updCeleb.FullName = celebrity.FullName;
            updCeleb.Nationality = celebrity.Nationality;
            updCeleb.ReqPhotoPath = celebrity.ReqPhotoPath;
            _context.SaveChanges();
            return true;
        }

        public List<Lifeevent> GetAllLifeevents() => _context.Lifeevents.ToList();
        public Lifeevent? GetLifeeventById(int id) => _context.Lifeevents.Find(id);
        public bool AddLifeevent(Lifeevent lifeevent)
        {
            _context.Lifeevents.Add(lifeevent);
            _context.SaveChanges();
            return true;
        }
        public bool DelLifeevent(int Id)
        {
            var delLifeevent = _context.Lifeevents.Find(Id);
            if (delLifeevent == null) return false;
            _context.Lifeevents.Remove(delLifeevent);
            _context.SaveChanges();
            return true;
        }
        public bool UpdLifeevent(int Id, Lifeevent lifeevent)
        {
            var updLifeevent = _context.Lifeevents.Find(Id);
            if (updLifeevent == null) return false;
            updLifeevent.CelebrityId = lifeevent.CelebrityId;
            updLifeevent.Date = lifeevent.Date;
            updLifeevent.Description = lifeevent.Description;
            updLifeevent.ReqPhotoPath = lifeevent.ReqPhotoPath;
            _context.SaveChanges();
            return true;
        }

        public List<Lifeevent> GetLifeeventsByCelebrityId(int celebrityId) => _context.Lifeevents.Where(
            l => l.CelebrityId == celebrityId).ToList();
        public Celebrity GetCelebrityByLifeeventId(int lifeeventId)
        {
            var result = (from l in _context.Lifeevents
                          join c in _context.Celebrities on l.CelebrityId equals c.Id
                          where l.Id == lifeeventId
                          select c).FirstOrDefault();
            return result ?? throw new Exception("Celebrity not found");
        }

        public void Dispose() { }
    }
}
