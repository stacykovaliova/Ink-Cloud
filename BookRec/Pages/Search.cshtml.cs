using BookRec.Models;
using BookReñ.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BookRec.Pages
{
    public class SearchModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public SearchModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public BookPreferences BookPreferences { get; set; }

        public async Task OnGetAsync()
        {
            BookPreferences = new BookPreferences
            {
                Author = await _context.Books.Select(b => b.Author).Distinct().ToListAsync(),
                Genre = await _context.Books.Select(b => b.Genre).Distinct().ToListAsync(),
                Year = await _context.Books.Select(b => b.Year).Distinct().ToListAsync(),
                Country = await _context.Books.Select(b => b.Country).Distinct().ToListAsync(),
                Rating = new List<int> { 1, 2, 3, 4, 5 },
                Page_Count = new List<int> { 100, 200, 300, 400, 500 }
            };
        }

        public async Task<IActionResult> OnPostSearchBooksAsync(List<string> Authors, List<string> Genres, List<int> Years, List<string> Countries, List<double> Ratings, List<int> PageCounts)
        {
            return RedirectToPage("SearchResults", new
            {
                authors = string.Join(",", Authors ?? new()),
                genres = string.Join(",", Genres ?? new()),
                years = string.Join(",", Years ?? new()),
                countries = string.Join(",", Countries ?? new()),
                ratings = string.Join(",", Ratings ?? new()),
                pageCounts = string.Join(",", PageCounts ?? new())
            });
        }
    }
}