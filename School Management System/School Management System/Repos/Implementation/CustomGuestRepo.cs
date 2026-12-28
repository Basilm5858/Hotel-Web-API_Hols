using Microsoft.EntityFrameworkCore;
using School_Management_System.Data;
using School_Management_System.Models;
using School_Management_System.Repos.Interfaces;

namespace School_Management_System.Repos.Implementation
{
    public class CustomGuestRepo : GenericRepo<Guest>, IGuest
    {
        private readonly My_AppContext _context;
        public CustomGuestRepo(My_AppContext context) : base(context)
        {
            _context = context;
        }
        public async Task<ICollection<Guest>> GetAllGuests()
        {
            return await _context.Guests
                .Include(x => x.Staffs)
                .Include(x => x.Room)
                .ToListAsync();
        }
    }
}
