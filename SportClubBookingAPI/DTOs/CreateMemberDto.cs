using System.ComponentModel.DataAnnotations;

namespace SportsClubBookingAPI.DTOs
{
    public class CreateMemberDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string MembershipType { get; set; } = "Standard";
    }
}