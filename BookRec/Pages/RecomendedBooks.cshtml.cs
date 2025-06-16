using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BookRec.Models;
using BookReñ.Data;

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

            var user = await _context.Accounts.FirstOrDefaultAsync(a => a.Username == Username);
            if (user == null)
                return RedirectToPage("/Authentication");

            var preferences = await _context.Preferences
                .Where(p => p.AccountId == user.Id)
                .ToListAsync();

            if (preferences == null || preferences.Count == 0)
            {
                Books = new List<Book>();
                return Page();
            }

            var genres = preferences
                .Where(p => !string.IsNullOrWhiteSpace(p.Genre))
                .SelectMany(p => p.Genre.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                .Distinct()
                .ToList();

            var authors = preferences
                .Where(p => !string.IsNullOrWhiteSpace(p.Authors))
                .SelectMany(p => p.Authors.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                .Distinct()
                .ToList();

            var countries = preferences
                .Where(p => !string.IsNullOrWhiteSpace(p.Country))
                .SelectMany(p => p.Country.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                .Distinct()
                .ToList();

            var minYear = preferences.Min(p => p.YearFrom);
            var maxYear = preferences.Max(p => p.YearTo);
            var minPages = preferences.Min(p => p.MinPageCount);
            var maxPages = preferences.Max(p => p.MaxPageCount);

            Books = await _context.Books
                .Where(b =>
                    genres.Contains(b.Genre) ||
                    authors.Contains(b.Author) ||
                    countries.Contains(b.Country) ||
                    (b.Year >= minYear && b.Year <= maxYear) ||
                    (b.Page_Count >= minPages && b.Page_Count <= maxPages)
                )
                .ToListAsync();

            return Page();
        }
    }
}
