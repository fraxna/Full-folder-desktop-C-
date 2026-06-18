using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace web_anjay_mabar.objek
{
    public class MyDbContext : DbContext
    {

        public DbSet<Player> more { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("MyDb");
        }

    }

    public class Player
    {
        public int ID { get; set; }
        public string nama { get; set; }
        public DateTime ttl { get; set; }
        public string ingame { get; set; }

        public string role { get; set; }
        public string rank { get; set; }
    }
}
