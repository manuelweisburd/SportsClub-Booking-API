using Microsoft.AspNetCore.Mvc;
using SportsClubBookingAPI.DTOs;
using SportsClubBookingAPI.Services;
using Microsoft.AspNetCore.Authorization;

namespace SportsClubBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookingResponseDto>>> GetAll()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(bookings);
        }

        [HttpPost]
        public async Task<ActionResult<BookingResponseDto>> Create(CreateBookingDto dto)
        {
            try
            {
                var created = await _bookingService.CreateBookingAsync(dto);
                return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var cancelled = await _bookingService.CancelBookingAsync(id);
            if (!cancelled)
                return NotFound(new { message = "Booking not found." });

            return NoContent();
        }
    }
}