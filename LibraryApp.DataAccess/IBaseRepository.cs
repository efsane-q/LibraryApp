using System.Collections.Generic;

namespace LibraryApp.DataAccess
{
    // DataAccess-dəki bütün Repository-lər bu interfeysdən miras alır
    public interface IBaseRepository<T> where T : class
    {
        List<T> GetAll();
        T GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
    }
}
