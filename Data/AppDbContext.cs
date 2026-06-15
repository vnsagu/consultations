using Microsoft.EntityFrameworkCore;
using Consultations.Models;

namespace Consultations.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<Consultation> Consultations { get; set; }

        public DbSet<Teacher> Teachers { get; set; }
    }
}