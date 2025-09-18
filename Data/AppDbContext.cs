using APIProject2.Model;
using Microsoft.EntityFrameworkCore;

namespace APIProject2.Data
{
    public class AppDbContext : DbContext 
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Products> products { get; set; }
    }
}
