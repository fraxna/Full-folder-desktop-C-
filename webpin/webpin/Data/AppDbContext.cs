using Microsoft.EntityFrameworkCore;
using webpin.Models;

namespace webpin.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Books> Books { get; set; }
    }
}
