using Microsoft.EntityFrameworkCore;
using SportsClubBookingAPI.Models;

namespace SportsClubBookingAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Member> Members => Set<Member>();
        public DbSet<Court> Courts => Set<Court>();
        public DbSet<Booking> Bookings => Set<Booking>();
    }
}