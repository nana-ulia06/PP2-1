using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace DAL_LES
{
    public interface IRepository : ICommon<Celebrity, Lifeevent>, ICelebrity, ILifeevent, IDisposable { }

    public interface ICelebrity<T>
    {
        List<T> GetAllCelebrities();
        T? GetCelebrityById(int id);
        bool AddCelebrity(T celebrity);
        bool DelCelebrity(int id);
        bool UpdateCelebrity(int id, T celebrity);
    }


    public interface ILifeevent<T>
    {
        List<T> GetAllLifeevents();
        T? GetLifeeventById(int id);
        bool AddLifeevent(T lifeevent);
        bool UpdateLifeevent(int id, T lifeevent);
        bool DelLifeevent(int id);
    }

    public interface ICommon<T1, T2>
    {
        List<T2> GetLifeeventsByCelebrityId(int celebrityId);
        T1 GetCelebrityByLifeeventId(int lifeeventId);  // Поправлено название метода на "GetCelebrityByLifeeventId"
    }

    public interface ICelebrity : ICelebrity<Celebrity>, IDisposable
    {
    }

    public interface ILifeevent : ILifeevent<Lifeevent>, IDisposable
    {
    }
}
