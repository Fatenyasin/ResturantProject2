using Microsoft.EntityFrameworkCore;
using ResturantProject.Models;

namespace ResturantProject.Models
{
    public class ResturantContext : DbContext
    {
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public ResturantContext(DbContextOptions<ResturantContext> options) : base(options)
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    UserName = "Faten",
                    Email = "faten@gmail.com"
                },
                new User
                {
                    UserId = 2,
                    UserName = "Layan",
                    Email = "Layan@gmail.com"
                },
                new User
                {
                    UserId = 3,
                    UserName = "Reem",
                    Email = "reem@gmail.com"


                }
                );

            modelBuilder.Entity<Reservation>().HasData(
                            new Reservation
                            {
                                ReservationId = 1,
                                UserId = 1,
                                NumberOfGuests = 4,
                                TableNumber = 5,
                                Status = "Confirmed",
                                ReservationDate = DateTime.Now.AddDays(1)
                            },
                            new Reservation
                            {
                                ReservationId = 2,
                                UserId = 2,
                                NumberOfGuests = 2,
                                TableNumber = 3,
                                Status = "Pending",
                                ReservationDate = DateTime.Now.AddDays(2)
                            },
                            new Reservation
                            {
                                ReservationId = 3,
                                UserId = 3,
                                NumberOfGuests = 6,
                                TableNumber = 8,
                                Status = "Cancelled",
                                ReservationDate = DateTime.Now.AddDays(3)
                            }
                            );

        }
    }
}