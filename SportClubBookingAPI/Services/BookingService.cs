using Microsoft.EntityFrameworkCore;
using SportsClubBookingAPI.Data;
using SportsClubBookingAPI.DTOs;
using SportsClubBookingAPI.Models;

namespace SportsClubBookingAPI.Services
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync()
        {
            return await _context.Bookings
                .Include(b => b.Member)
                .Include(b => b.Court)
                .Select(b => new BookingResponseDto
                {
                    Id = b.Id,
                    MemberName = b.Member != null ? b.Member.FullName : "Unknown",
                    CourtName = b.Court != null ? b.Court.Name : "Unknown",
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    TotalPrice = b.TotalPrice,
                    Status = b.Status
                })
                .ToListAsync();
        }

        public async Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto dto)
        {
            if (dto.EndTime <= dto.StartTime)
                throw new ArgumentException("End time must be after start time.");

            var member = await _context.Members.FindAsync(dto.MemberId)
                ?? throw new KeyNotFoundException("Member not found.");

            if (!member.IsActive)
                throw new InvalidOperationException("Member account is inactive.");

            var court = await _context.Courts.FindAsync(dto.CourtId)
                ?? throw new KeyNotFoundException("Court not found.");

            // Validar que no exista otra reserva confirmada que se superponga en esa cancha
            bool isOverlapping = await _context.Bookings.AnyAsync(b =>
                b.CourtId == dto.CourtId &&
                b.Status == "Confirmed" &&
                dto.StartTime < b.EndTime &&
                dto.EndTime > b.StartTime);

            if (isOverlapping)
                throw new InvalidOperationException("The court is already booked for the selected time range.");

            // Calcular precio total según duración en horas
            var durationHours = (decimal)(dto.EndTime - dto.StartTime).TotalHours;
            var totalPrice = Math.Round(durationHours * court.HourlyRate, 2);

            var booking = new Booking
            {
                MemberId = dto.MemberId,
                CourtId = dto.CourtId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                TotalPrice = totalPrice,
                Status = "Confirmed"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return new BookingResponseDto
            {
                Id = booking.Id,
                MemberName = member.FullName,
                CourtName = court.Name,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status
            };
        }

        public async Task<bool> CancelBookingAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return false;

            booking.Status = "Cancelled";
            await _context.SaveChangesAsync();
            return true;
        }
    }
}