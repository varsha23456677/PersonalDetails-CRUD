
using Microsoft.EntityFrameworkCore;
using PersonalDetailsApi.Models;

namespace PersonalDetailsApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Person> Persons { get; set; } = null!;
    }
}
