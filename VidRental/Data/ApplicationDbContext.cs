using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace VidRental.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<CustomersInfo> CustomersInfo { get; set; }
        public DbSet<Movie> Movie { get; set; }
        public DbSet<Booking> Booking { get; set; }
        public DbSet<ModeofPayment> ModeofPayment { get; set; }
    }
}
