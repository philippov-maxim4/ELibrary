using ELibrary.Core.Entityes;
using Microsoft.EntityFrameworkCore;

namespace ELibrary.Core
{
    public class AppContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Author> Authors { get; set; }
        public AppContext() {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=KOMPUTER\\SQLEXPRESS;Database=ELibrary;Trusted_Connection=True;TrustServerCertificate=True;");
        }


    }
}
