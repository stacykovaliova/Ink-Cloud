using BookRec.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Principal;

namespace BookReс.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<UserPreference> Preferences { get; set; }
        public DbSet<RecommendedBook> RecommendedBooks { get; set; }
        public DbSet<FavoriteBook> Favorite_Books { get; set; }

    }
}