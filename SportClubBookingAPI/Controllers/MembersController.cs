using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsClubBookingAPI.Data;
using SportsClubBookingAPI.DTOs;
using SportsClubBookingAPI.Models;

namespace SportsClubBookingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MembersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Member>>> GetAll()
        {
            return Ok(await _context.Members.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult<Member>> Create(CreateMemberDto dto)
        {
            var member = new Member
            {
                FullName = dto.FullName,
                Email = dto.Email,
                MembershipType = dto.MembershipType
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = member.Id }, member);
        }
    }
}