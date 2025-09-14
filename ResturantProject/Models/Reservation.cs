namespace ResturantProject.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public int NumberOfGuests { get; set; }
        public int TableNumber { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled
        public DateTime ReservationDate { get; set; }

    }
}
