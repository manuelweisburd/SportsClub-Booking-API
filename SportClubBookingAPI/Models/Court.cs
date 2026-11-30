namespace SportsClubBookingAPI.Models
{
    public class Court
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Ej: "Cancha 1 - Sintético"
        public string SportType { get; set; } = string.Empty; // Ej: "Hockey", "Fútbol 5"
        public decimal HourlyRate { get; set; }

        public List<Booking> Bookings { get; set; } = new();
    }
}