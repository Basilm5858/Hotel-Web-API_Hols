using School_Management_System.Models;

namespace School_Management_System.Repos.Interfaces
{
    public interface IGenericRepo<T> where T: class
    {
        Task<ICollection<T>> GetAll();
        Task<T?> GetById(int id);
        Task Add(T item);
        void Delete(T item);
        Task Save();
    }
}
