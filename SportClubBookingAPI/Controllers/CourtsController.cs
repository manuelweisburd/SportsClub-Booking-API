using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsClubBookingAPI.Data;
using SportsClubBookingAPI.DTOs;
using SportsClubBookingAPI.Models;

namespace SportsClubBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourtsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CourtsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Court>>> GetAll()
        {
            return Ok(await _context.Courts.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<Court>> Create(CreateCourtDto dto)
        {
            var court = new Court
            {
                Name = dto.Name,
                SportType = dto.SportType,
                HourlyRate = dto.HourlyRate
            };

            _context.Courts.Add(court);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = court.Id }, court);
        }
    }
}