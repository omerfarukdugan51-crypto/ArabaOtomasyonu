using Microsoft.EntityFrameworkCore;
using ArabaOtomasyonu.Models;

namespace ArabaOtomasyonu.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Arac> Araclar { get; set; }
    }
}