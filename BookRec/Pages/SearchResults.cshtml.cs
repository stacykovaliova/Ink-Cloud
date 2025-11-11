using BookRec.Models;
using BookRec.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BookRec.Pages
{
    public class SearchResultsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public SearchResultsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Book> Books { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string Authors { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Genres { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Countries { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Years { get; set; }

        [BindProperty(SupportsGet = true)]
        public string PageCounts { get; set; }

        public async Task OnGetAsync()
        {
            string testGenre = TempData["TestGenre"] as string ?? HttpContext.Session.GetString("TestGenre");

            var query = _context.Book
                .Include(b => b.Author).ThenInclude(a => a.Country)
                .Include(b => b.BookGenres).ThenInclude(bg => bg.Genre)
                .AsQueryable();

            if (!string.IsNullOrEmpty(testGenre))
            {
                query = query.Where(b => b.BookGenres.Any(bg => bg.Genre.GenreName == testGenre));
            }
            else
            {

                var authorList = (Authors ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(a => a.Trim())
                    .ToList();

                var genreList = (Genres ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(g => g.Trim())
                    .ToList();

                var countryList = (Countries ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(c => c.Trim())
                    .ToList();

                var yearList = (Years ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList();

                var pageCountList = (PageCounts ?? "")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToList();

                if (authorList.Any())
                {
                    query = query.Where(b => authorList.Contains(b.Author.LastName + " " + b.Author.FirstName));
                }

                if (genreList.Any())
                {
                    query = query.Where(b => b.BookGenres.Any(bg => genreList.Contains(bg.Genre.GenreName)));
                }

                if (countryList.Any())
                {
                    query = query.Where(b => b.Author.Country != null && countryList.Contains(b.Author.Country.CountryName));
                }

                if (yearList.Any())
                {
                    query = query.Where(b => b.YearWritten.HasValue && yearList.Contains(b.YearWritten.Value));
                }

                if (pageCountList.Any())
                {
                    query = query.Where(b => b.PageCount.HasValue && pageCountList.Contains(b.PageCount.Value));
                }
            }

            Books = await query.Distinct().ToListAsync();
        }


        public async Task<IActionResult> OnPostSaveBooksAsync(List<int> selectedBookIds)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                TempData["Message"] = "Чтобы сохранить книги, войдите в аккаунт.";
                return RedirectToPage("/Authentication");
            }

            var user = await _context.Account.FirstOrDefaultAsync(a => a.Username == username);
            if (user == null)
            {
                TempData["Message"] = "Пользователь не найден.";
                return RedirectToPage("/Authentication");
            }

            foreach (var bookId in selectedBookIds)
            {
                bool exists = await _context.Set<GroupAccountBook>()
                    .AnyAsync(ab => ab.IdAccount == user.IdAccount && ab.IdBook == bookId);

                if (!exists)
                {
                    _context.Set<GroupAccountBook>().Add(new GroupAccountBook
                    {
                        IdAccount = user.IdAccount,
                        IdBook = bookId
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Message"] = "Книги успешно сохранены в аккаунт!";
            return RedirectToPage("/RecomendedBooks");
        }
    }
}
