using Microsoft.EntityFrameworkCore;
using SevenCroresElevators.Models;

namespace SevenCroresElevators.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ContactMessage> ContactMessages { get; set; }
    }
}
