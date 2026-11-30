using SportsClubBookingAPI.DTOs;

namespace SportsClubBookingAPI.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync();
        Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto dto);
        Task<bool> CancelBookingAsync(int id);
    }
}