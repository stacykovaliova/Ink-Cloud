using BookRec.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BookReñ.Data;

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
            Book = await _context.Books.FindAsync(id);

            if (Book == null)
            {
                return NotFound(); 
            }

            return Page();
        }
    }
}
