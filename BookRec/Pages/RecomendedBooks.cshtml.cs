using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BookRec.Models;
using BookRec.Data;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace BookRec.Pages
{
    public class RecomendedBooksModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public RecomendedBooksModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public string Username { get; set; }
        public List<Book> Books { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            Username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(Username))
                return RedirectToPage("/Authentication");

            var user = await _context.Account
                .Include(a => a.AccountAuthors).ThenInclude(aa => aa.Author)
                .Include(a => a.AccountGenres).ThenInclude(ag => ag.Genre)
                .Include(a => a.AccountCountries).ThenInclude(ac => ac.Country)
                .Include(a => a.AccountBooks).ThenInclude(ab => ab.Book)
                .FirstOrDefaultAsync(a => a.Username == Username);

            if (user == null)
                return RedirectToPage("/Authentication");

            // Предпочтения пользователя
            var preferredAuthors = user.AccountAuthors?.Select(aa => aa.Author.IdAuthor).ToList() ?? new List<int>();
            var preferredGenres = user.AccountGenres?.Select(ag => ag.Genre.IdGenre).ToList() ?? new List<int>();
            var preferredCountries = user.AccountCountries?.Select(ac => ac.Country.IdCountry).ToList() ?? new List<int>();

            // Получаем книги по предпочтениям
            var recommendedBooks = await _context.Book
                .Include(b => b.Author).ThenInclude(a => a.Country)
                .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre)
                .Where(b =>
                    (b.Author != null && preferredAuthors.Contains(b.Author.IdAuthor)) ||
                    b.BookGenres.Any(bg => preferredGenres.Contains(bg.IdGenre)) ||
                    (b.Author != null && b.Author.IdCountry.HasValue && preferredCountries.Contains(b.Author.IdCountry.Value))
                )
                .ToListAsync();

            // Добавляем книги, которые уже сохранены у пользователя
            var savedBooks = await _context.GroupAccountBook
                .Include(ab => ab.Book)
                    .ThenInclude(b => b.Author)               
                .Where(ab => ab.IdAccount == user.IdAccount)
                .Select(ab => ab.Book)
                .ToListAsync() ?? new List<Book>();


            // Объединяем результаты без дубликатов
            Books = recommendedBooks
                .Union(savedBooks)
                .Distinct()
                .ToList();

            return Page();
        }
    }
}
