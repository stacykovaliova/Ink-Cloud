using BookRec.Data;
using BookRec.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookRec.Pages
{
    public class InfoBookModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public InfoBookModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Book Book { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Загружаем книгу вместе с автором, страной и жанрами
            Book = await _context.Book
                .Include(b => b.Author)
                    .ThenInclude(a => a.Country)
                .Include(b => b.BookGenres)
                    .ThenInclude(bg => bg.Genre)
                .FirstOrDefaultAsync(b => b.IdBook == id);

            if (Book == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
