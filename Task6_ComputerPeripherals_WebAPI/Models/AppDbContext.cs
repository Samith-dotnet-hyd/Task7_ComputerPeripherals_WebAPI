using Microsoft.EntityFrameworkCore;
namespace Task6_ComputerPeripherals_WebAPI.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Peripheral> Peripherals { get; set; }

    }
}
