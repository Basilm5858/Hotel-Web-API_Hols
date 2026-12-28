using Microsoft.EntityFrameworkCore;
using School_Management_System.Models;

namespace School_Management_System.Data
{
    public class My_AppContext : DbContext
    {
        public My_AppContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<Guest> Guests { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Room>().HasIndex(x => x.RoomNumber);
            modelBuilder.Entity<Guest>()
                .HasMany(x => x.Staffs)
                .WithMany(x => x.Guests)
                .UsingEntity(x => x.ToTable("GuestStaff"));

            modelBuilder.Entity<Guest>()
                .HasOne(x => x.Room)
                .WithOne(x => x.Guest)
                .HasForeignKey<Room>(x => x.GuestId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Department>()
                .HasMany(x => x.Staffs)
                .WithOne(x => x.Department)
                .HasForeignKey(x => x.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Guest>().HasData(new Guest { Id = 1, Name = "Basil", Email = "b@gmail.com" });
            modelBuilder.Entity<Guest>().HasData(new Guest { Id = 2, Name = "Mohamed", Email = "m@gmail.com" });

            modelBuilder.Entity<Department>().HasData(new Department { Id = 1, Description = "eregfbdbe", Name = "test1" });
            modelBuilder.Entity<Department>().HasData(new Department { Id = 2, Description = "eregsaffbdbe", Name = "test2" });

            modelBuilder.Entity<Room>().HasData(new Room { Id = 1, GuestId = 1, RoomNumber = "111", Type = "test2" });
            modelBuilder.Entity<Room>().HasData(new Room { Id = 2, GuestId = 2, RoomNumber = "112", Type = "test2" });

            modelBuilder.Entity<Staff>().HasData(new Staff { Id = 1, DepartmentId = 1, Email = "s1@gmail.com", Name = "staff1", Phone = "01158589063" });
            modelBuilder.Entity<Staff>().HasData(new Staff { Id = 2, DepartmentId = 2, Email = "s2@gmail.com", Name = "staff1", Phone = "01158586063" });


            base.OnModelCreating(modelBuilder);
        }
    }
}
