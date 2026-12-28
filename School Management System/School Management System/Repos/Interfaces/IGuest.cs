using School_Management_System.Models;

namespace School_Management_System.Repos.Interfaces
{
    public interface IGuest : IGenericRepo<Guest>
    {
        Task<ICollection<Guest>> GetAllGuests();

    }
}
