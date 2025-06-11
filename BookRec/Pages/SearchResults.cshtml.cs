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

        public List<Book> Books { get; set; }

        public async Task OnGetAsync(string authors, string genres, string years, string ratings, string pageCounts)
        {
            var authorsList = string.IsNullOrEmpty(authors) ? new List<string>() : authors.Split(',').ToList();
            var genresList = string.IsNullOrEmpty(genres) ? new List<string>() : genres.Split(',').ToList();
            var yearsList = string.IsNullOrEmpty(years) ? new List<int>() : years.Split(',').Select(int.Parse).ToList();
            var ratingsList = string.IsNullOrEmpty(ratings) ? new List<double>() : ratings.Split(',').Select(double.Parse).ToList();
            var pageCountsList = string.IsNullOrEmpty(pageCounts) ? new List<int>() : pageCounts.Split(',').Select(int.Parse).ToList();

            var hasAnyFilter = authorsList.Any() || genresList.Any() || yearsList.Any() || ratingsList.Any() || pageCountsList.Any();

            Books = await _context.Books
                .Where(b =>
                    (!hasAnyFilter) ||
                    (authorsList.Contains(b.Author)) ||
                    (genresList.Contains(b.Genre)) ||
                    (yearsList.Contains(b.Year)) ||
                    (ratingsList.Contains(b.Rating)) ||
                    (pageCountsList.Contains(b.Page_Count))
                )
                .Distinct()
                .ToListAsync();
        }


    }
}
