using System.ComponentModel.DataAnnotations;

namespace ResturantProject.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string? UserName { get; set; }
        [Required]
        public string? Email { get; set; }
     
        public string? Password { get; set; }
        public String? Phone { get; set; }
        public DateTime Createdat { get; set; } = DateTime.UtcNow;
        public List<Reservation>? Reservation { get; set; }
        public object Reservations { get; internal set; }
    }
}
