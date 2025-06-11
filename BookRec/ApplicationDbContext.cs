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
    }
}