using BookRec.Data;
using BookRec.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookRec.Pages
{
    public class NewBooksModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public NewBooksModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Book> Books { get; set; } = new();

        public async Task OnGetAsync()
        {
            Books = await _context.Book
                .Include(b => b.Author)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
    }
}
