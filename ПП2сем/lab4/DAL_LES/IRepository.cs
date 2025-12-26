namespace DAL_LES
{
    public interface IRepository : ICommon, ICelebrity, ILifeevent { }
    public interface ICelebrity : ICelebrity<Celebrity> { }
    public interface ICelebrity<T> : IDisposable
    {
        List<T> GetAllCelebrities();
        T? GetCelebrityById(int Id);
        bool DelCelebrity(int Id);
        bool AddCelebrity(T celebrity);
        bool UpdCelebrity(int Id, T celebrity);
    }
    public class Celebrity
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Nationality { get; set; }
        public string? ReqPhotoPath { get; set; }
        public List<Lifeevent> Lifeevents { get; set; } = new();
    }
    public interface ILifeevent : ILifeevent<Lifeevent> { }
    public interface ILifeevent<T> : IDisposable
    {
        List<T> GetAllLifeevents();
        T? GetLifeeventById(int Id);
        bool DelLifeevent(int Id);
        bool AddLifeevent(T lifeevent);
        bool UpdLifeevent(int Id, T lifeevent);
    }
    public class Lifeevent
    {
        public int Id { get; set; }
        public int CelebrityId { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public string? ReqPhotoPath { get; set; }

        public Celebrity Celebrity { get; set; }
    }
    public interface ICommon : ICommon<Celebrity, Lifeevent> { }
    public interface ICommon<T1, T2> : ICelebrity<T1>, ILifeevent<T2>
    {
        List<T2> GetLifeeventsByCelebrityId(int celebrityId);
        T1 GetCelebrityByLifeeventId(int lifeeventId);
    }
}
