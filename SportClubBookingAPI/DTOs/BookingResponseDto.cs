namespace SportsClubBookingAPI.DTOs
{
    public class BookingResponseDto
    {
        public int Id { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string CourtName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}