using LibraryConsoleApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryConsoleApp.Data
{
    public class LibraryDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "server=localhost;database=LibraryDB;user=root;password=Shikha@8585;",
                new MySqlServerVersion(new Version(8, 0, 36))
            );
        }
    }
}
