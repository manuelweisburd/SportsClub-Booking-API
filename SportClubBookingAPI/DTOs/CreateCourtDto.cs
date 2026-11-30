using System.ComponentModel.DataAnnotations;

namespace SportsClubBookingAPI.DTOs
{
    public class CreateCourtDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string SportType { get; set; } = string.Empty;

        [Range(1, 1000000)]
        public decimal HourlyRate { get; set; }
    }
}