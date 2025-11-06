using System;

namespace ManagerConsoleApp
{
    public interface IManager<T> where T : BaseEntity
    {
        void Add(T entity);
        void Remove(int id);
        void Update(T entity);
        T GetById(int id);
        List<T> GetAll();
    }
}
