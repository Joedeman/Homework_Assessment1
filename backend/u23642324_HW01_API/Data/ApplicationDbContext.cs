using Microsoft.EntityFrameworkCore;
using u23642324_HW01_API.Models;

namespace u23642324_HW01_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
