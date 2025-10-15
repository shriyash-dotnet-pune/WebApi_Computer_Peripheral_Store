using Microsoft.EntityFrameworkCore;
using WebApi_Computer_Peripheral_Store.Models;

namespace WebApi_Computer_Peripheral_Store.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Peripheral> Peripherals { get; set; }
    }
}
