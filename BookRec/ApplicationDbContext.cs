using BookRec.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Principal;

namespace BookRec.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Account> Account { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<Author> Author { get; set; }
        public DbSet<Genre> Genre { get; set; }
        public DbSet<Book> Book { get; set; }

        public DbSet<GroupBookGenre> GroupBookGenre { get; set; }
        public DbSet<GroupAccountGenre> GroupAccountGenre { get; set; }
        public DbSet<GroupAccountBook> GroupAccountBook { get; set; }
        public DbSet<GroupAccountAuthor> GroupAccountAuthor { get; set; }
        public DbSet<GroupAccountCountry> GroupAccountCountry { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Составные ключи для M:N таблиц
            modelBuilder.Entity<GroupBookGenre>().HasKey(g => new { g.IdBook, g.IdGenre });
            modelBuilder.Entity<GroupAccountGenre>().HasKey(g => new { g.IdAccount, g.IdGenre });
            modelBuilder.Entity<GroupAccountBook>().HasKey(g => new { g.IdAccount, g.IdBook });
            modelBuilder.Entity<GroupAccountAuthor>().HasKey(g => new { g.IdAccount, g.IdAuthor });
            modelBuilder.Entity<GroupAccountCountry>().HasKey(g => new { g.IdAccount, g.IdCountry });
        }
    }
}
