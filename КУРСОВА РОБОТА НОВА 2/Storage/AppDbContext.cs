using Microsoft.EntityFrameworkCore;
using КУРСОВА_РОБОТА_НОВА_2.Models;

namespace КУРСОВА_РОБОТА_НОВА_2.Storage
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<UserBook> Books { get; set; }
    }
}

