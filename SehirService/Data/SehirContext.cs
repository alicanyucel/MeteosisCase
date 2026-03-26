using Microsoft.EntityFrameworkCore;
using SehirService.Models;

namespace SehirService.Data
{
    public class SehirContext : DbContext
    {
        public SehirContext(DbContextOptions<SehirContext> options) : base(options) { }
        public DbSet<Sehir> Sehirs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sehir>().HasData(
                new Sehir { Id = 1, Name = "ankara", Data1 = 1, Data2 = 3, Data3 = 4, Data4 = 10, Data5 = 23, Data6 = 8, Data7 = 10.2, Data8 = 34.2 },
                new Sehir { Id = 2, Name = "istanbul", Data1 = 5, Data2 = 6, Data3 = 1.4, Data4 = 2, Data5 = 14, Data6 = 19 },
                new Sehir { Id = 3, Name = "izmir", Data1 = 2, Data2 = 3, Data3 = 4, Data4 = 2, Data5 = 7, Data6 = 8, Data7 = 9 }
            );
        }
    }
}