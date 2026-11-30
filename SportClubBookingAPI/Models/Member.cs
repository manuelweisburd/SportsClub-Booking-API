namespace SportsClubBookingAPI.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MembershipType { get; set; } = "Standard"; // Standard, Premium
        public bool IsActive { get; set; } = true;

        public List<Booking> Bookings { get; set; } = new();
    }
}