using BookRec.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookReс.Data;

namespace BookRec
{
    public class PopularBooksModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public PopularBooksModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Book> Books { get; set; }

        public async Task OnGetAsync()
        {
            Books = await _context.Books
                .OrderByDescending(b => b.Rating)
                .ThenBy(b => b.Title)
                .Take(8)
                .ToListAsync();
        }
    }
}