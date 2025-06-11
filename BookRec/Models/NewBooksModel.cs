using BookRec.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookReс.Data;

namespace BookRec
{
    public class NewBooksModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public NewBooksModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Book> Books { get; set; }

        public async Task OnGetAsync()
        {
            // Загружаем данные из таблицы books
            Books = await _context.Books.ToListAsync();
        }
    }
}