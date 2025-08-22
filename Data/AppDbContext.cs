using Microsoft.EntityFrameworkCore;
using netdemoTarea5_JFVG.Models;

namespace netdemoTarea5_JFVG.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Planta> plantas { get; set; }
    }
}

