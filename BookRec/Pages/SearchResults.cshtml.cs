using BookRec.Models;
using BookReñ.Data;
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

        [BindProperty]
        public string Authors { get; set; }

        [BindProperty]
        public string Genres { get; set; }

        [BindProperty]
        public string Years { get; set; }

        [BindProperty]
        public string Countries { get; set; }

        [BindProperty]
        public string Ratings { get; set; }

        [BindProperty]
        public string PageCounts { get; set; }

        public async Task OnGetAsync(string authors, string genres, string years, string countries, string ratings, string pageCounts)
        {
            Authors = authors;
            Genres = genres;
            Years = years;
            Countries = countries;
            Ratings = ratings;
            PageCounts = pageCounts;

            var authorsList = string.IsNullOrEmpty(authors) ? new List<string>() : authors.Split(',').ToList();
            var genresList = string.IsNullOrEmpty(genres) ? new List<string>() : genres.Split(',').ToList();
            var yearsList = string.IsNullOrEmpty(years) ? new List<int>() : years.Split(',').Select(int.Parse).ToList();
            var countriesList = string.IsNullOrEmpty(countries) ? new List<string>() : countries.Split(',').ToList();
            var ratingsList = string.IsNullOrEmpty(ratings) ? new List<double>() : ratings.Split(',').Select(double.Parse).ToList();
            var pageCountsList = string.IsNullOrEmpty(pageCounts) ? new List<int>() : pageCounts.Split(',').Select(int.Parse).ToList();

            var hasAnyFilter = authorsList.Any() || genresList.Any() || yearsList.Any() || countriesList.Any() || ratingsList.Any() || pageCountsList.Any();

            Books = await _context.Books
                .Where(b =>
                    //!hasAnyFilter ||
                    authorsList.Contains(b.Author) ||
                    genresList.Contains(b.Genre) ||
                    yearsList.Contains(b.Year) ||
                    countriesList.Contains(b.Country) ||
                    ratingsList.Contains(b.Rating) ||
                    pageCountsList.Contains(b.Page_Count)
                )
                .Distinct()
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostSaveRecommendationsAsync()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToPage("/Authentication");

            var user = await _context.Accounts.FirstOrDefaultAsync(a => a.Username == username);
            if (user == null)
                return RedirectToPage("/Authentication");

            var authorsList = Authors?.Split(',').ToList() ?? new();
            var genresList = Genres?.Split(',').ToList() ?? new();
            var yearsList = Years?.Split(',').Select(int.Parse).ToList() ?? new();
            var countriesList = Countries?.Split(',').ToList() ?? new();
            var ratingsList = Ratings?.Split(',').Select(double.Parse).ToList() ?? new();
            var pageCountsList = PageCounts?.Split(',').Select(int.Parse).ToList() ?? new();

            var preference = new UserPreference
            {
                AccountId = user.Id,
                Authors = string.Join(", ", authorsList),
                Genre = string.Join(", ", genresList),
                Country = string.Join(", ", countriesList),
                YearFrom = yearsList.Any() ? yearsList.Min() : 0,
                YearTo = yearsList.Any() ? yearsList.Max() : 0,
                MinPageCount = pageCountsList.Any() ? pageCountsList.Min() : 0,
                MaxPageCount = pageCountsList.Any() ? pageCountsList.Max() : 0
            };
            _context.Preferences.Add(preference);

            var books = await _context.Books.Where(b =>
                authorsList.Contains(b.Author) ||
                genresList.Contains(b.Genre) ||
                countriesList.Contains(b.Country) ||
                yearsList.Contains(b.Year) ||
                ratingsList.Contains(b.Rating) ||
                pageCountsList.Contains(b.Page_Count)
            ).ToListAsync();

            foreach (var book in books)
            {
                _context.RecommendedBooks.Add(new RecommendedBook
                {
                    AccountId = user.Id,
                    BookId = book.Id,
                    RecommendedAt = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("/Account", new { message = "saved" });
        }
    }
}
