using System.ComponentModel.DataAnnotations;

namespace SportsClubBookingAPI.DTOs
{
    public class CreateBookingDto
    {
        [Required]
        public int MemberId { get; set; }

        [Required]
        public int CourtId { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }
    }
}