using Microsoft.EntityFrameworkCore;
using ResturantProject.Models;

namespace ResturantProject
{
    public class UserContext : DbContext
    {
        public UserContext(DbContextOptions<UserContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<User> User { get; internal set; }
    }
}
