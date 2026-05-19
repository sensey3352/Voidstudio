using Microsoft.EntityFrameworkCore;
using VoidStudio.Models;

namespace VoidStudio.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Artist> Artists { get; set; }

        public DbSet<TattooWork> TattooWorks { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<Review> Reviews { get; set; }

        public DbSet<Admin> Admins { get; set; }
    }
}
