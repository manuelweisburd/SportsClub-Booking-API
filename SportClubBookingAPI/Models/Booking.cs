namespace SportsClubBookingAPI.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public Member? Member { get; set; }

        public int CourtId { get; set; }
        public Court? Court { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Confirmed"; // Confirmed, Cancelled
    }
}