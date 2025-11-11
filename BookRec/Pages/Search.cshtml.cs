using BookRec.Data;
using BookRec.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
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

        public BookPreferences BookPreferences { get; set; } = new();

        [BindProperty]
        public List<string> SelectedAuthors { get; set; } = new();

        [BindProperty]
        public List<string> SelectedGenres { get; set; } = new();

        [BindProperty]
        public List<int> SelectedYears { get; set; } = new();

        [BindProperty]
        public List<string> SelectedCountries { get; set; } = new();

        [BindProperty]
        public List<int> SelectedPageCounts { get; set; } = new();

        public async Task OnGetAsync()
        {
            LoadFiltersFromSession();
            BookPreferences = await GetBookPreferencesAsync();
        }

        public async Task<IActionResult> OnPostSearchBooksAsync()
        {
            SaveFiltersToSession();
            BookPreferences = await GetBookPreferencesAsync();

            return RedirectToPage("SearchResults", new
            {
                authors = string.Join(",", SelectedAuthors ?? new()),
                genres = string.Join(",", SelectedGenres ?? new()),
                years = string.Join(",", SelectedYears ?? new()),
                countries = string.Join(",", SelectedCountries ?? new()),
                pageCounts = string.Join(",", SelectedPageCounts ?? new())
            });
        }

        public async Task<IActionResult> OnPostSaveFiltersAsync()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                TempData["Message"] = "Чтобы сохранить фильтры, войдите в аккаунт.";
                return RedirectToPage("/Authentication");
            }

            var user = await _context.Account.FirstOrDefaultAsync(a => a.Username == username);
            if (user == null)
            {
                TempData["Message"] = "Пользователь не найден.";
                return RedirectToPage("/Authentication");
            }

            // -----------------------------
            // Сохраняем авторов
            foreach (var authorName in SelectedAuthors)
            {
                var author = await _context.Author
                    .FirstOrDefaultAsync(a => a.LastName + " " + a.FirstName == authorName);

                if (author != null)
                {
                    bool exists = await _context.GroupAccountAuthor
                        .AnyAsync(ga => ga.IdAccount == user.IdAccount && ga.IdAuthor == author.IdAuthor);

                    if (!exists)
                    {
                        _context.GroupAccountAuthor.Add(new GroupAccountAuthor
                        {
                            IdAccount = user.IdAccount,
                            IdAuthor = author.IdAuthor
                        });
                    }
                }
            }

            // Сохраняем жанры
            foreach (var genreName in SelectedGenres)
            {
                var genre = await _context.Genre.FirstOrDefaultAsync(g => g.GenreName == genreName);
                if (genre != null)
                {
                    bool exists = await _context.GroupAccountGenre
                        .AnyAsync(gg => gg.IdAccount == user.IdAccount && gg.IdGenre == genre.IdGenre);

                    if (!exists)
                    {
                        _context.GroupAccountGenre.Add(new GroupAccountGenre
                        {
                            IdAccount = user.IdAccount,
                            IdGenre = genre.IdGenre
                        });
                    }
                }
            }

            // Сохраняем страны
            foreach (var countryName in SelectedCountries)
            {
                var country = await _context.Country.FirstOrDefaultAsync(c => c.CountryName == countryName);
                if (country != null)
                {
                    bool exists = await _context.GroupAccountCountry
                        .AnyAsync(gc => gc.IdAccount == user.IdAccount && gc.IdCountry == country.IdCountry);

                    if (!exists)
                    {
                        _context.GroupAccountCountry.Add(new GroupAccountCountry
                        {
                            IdAccount = user.IdAccount,
                            IdCountry = country.IdCountry
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            TempData["Message"] = "Фильтры успешно сохранены в ваш аккаунт!";
            return RedirectToPage("/Account");
        }

        private async Task<BookPreferences> GetBookPreferencesAsync()
        {
            return new BookPreferences
            {
                Author = await _context.Author
                    .Select(a => a.LastName + " " + a.FirstName)
                    .Distinct()
                    .ToListAsync(),

                Genre = await _context.Genre
                    .Select(g => g.GenreName)
                    .Distinct()
                    .ToListAsync(),

                Country = await _context.Country
                    .Select(c => c.CountryName)
                    .Distinct()
                    .ToListAsync(),

                Year = await _context.Book
                    .Select(b => b.YearWritten)
                    .Where(y => y.HasValue)
                    .Select(y => y.Value)
                    .Distinct()
                    .OrderBy(y => y)
                    .ToListAsync(),

                Page_Count = new List<int> { 50, 100, 200, 300, 400, 500, 600, 700 }
            };
        }

        private void SaveFiltersToSession()
        {
            HttpContext.Session.SetString("SelectedAuthors", JsonSerializer.Serialize(SelectedAuthors));
            HttpContext.Session.SetString("SelectedGenres", JsonSerializer.Serialize(SelectedGenres));
            HttpContext.Session.SetString("SelectedYears", JsonSerializer.Serialize(SelectedYears));
            HttpContext.Session.SetString("SelectedCountries", JsonSerializer.Serialize(SelectedCountries));
            HttpContext.Session.SetString("SelectedPageCounts", JsonSerializer.Serialize(SelectedPageCounts));
        }

        private void LoadFiltersFromSession()
        {
            if (HttpContext.Session.TryGetValue("SelectedAuthors", out var a))
                SelectedAuthors = JsonSerializer.Deserialize<List<string>>(a) ?? new();

            if (HttpContext.Session.TryGetValue("SelectedGenres", out var g))
                SelectedGenres = JsonSerializer.Deserialize<List<string>>(g) ?? new();

            if (HttpContext.Session.TryGetValue("SelectedYears", out var y))
                SelectedYears = JsonSerializer.Deserialize<List<int>>(y) ?? new();

            if (HttpContext.Session.TryGetValue("SelectedCountries", out var c))
                SelectedCountries = JsonSerializer.Deserialize<List<string>>(c) ?? new();

            if (HttpContext.Session.TryGetValue("SelectedPageCounts", out var p))
                SelectedPageCounts = JsonSerializer.Deserialize<List<int>>(p) ?? new();
        }

        // ---------------------------
        // ТЕСТ 1
        // ---------------------------
        public async Task<IActionResult> OnPostTakeQuiz1Async()
        {
            var answers = new List<string>
            {
                Request.Form["Q1"],
                Request.Form["Q2"],
                Request.Form["Q3"],
                Request.Form["Q4"],
                Request.Form["Q5"]
            };

            var genres = MapQuiz1ToGenres(answers);
            var mostFrequentGenre = genres
                .GroupBy(g => g)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(mostFrequentGenre))
                mostFrequentGenre = "Драма"; // значение по умолчанию

            return RedirectToPage("SearchResults", new
            {
                genres = mostFrequentGenre
            });
        }

        // ---------------------------
        // ТЕСТ 2
        // ---------------------------
        public async Task<IActionResult> OnPostTakeQuiz2Async()
        {
            var answers = new List<string>
            {
                Request.Form["Q1"],
                Request.Form["Q2"],
                Request.Form["Q3"],
                Request.Form["Q4"],
                Request.Form["Q5"]
            };

            var genres = MapQuiz2ToGenres(answers);
            var mostFrequentGenre = genres
                .GroupBy(g => g)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(mostFrequentGenre))
                mostFrequentGenre = "Драма";

            return RedirectToPage("SearchResults", new
            {
                genres = mostFrequentGenre
            });
        }

        // ---------------------------
        // Маппинг ответов теста 1
        // ---------------------------
        private List<string> MapQuiz1ToGenres(List<string> answers)
        {
            var genres = new List<string>();

            foreach (var ans in answers)
            {
                switch (ans)
                {
                    case "A":
                        genres.Add("Фэнтези");
                        break;
                    case "B":
                        genres.Add("Драма");
                        break;
                    case "C":
                        genres.Add("Роман");
                        break;
                    case "D":
                        genres.Add("Приключения");
                        break;
                    case "E":
                        genres.Add("Притча");
                        break;
                }
            }

            return genres;
        }

        // ---------------------------
        // Маппинг ответов теста 2
        // ---------------------------
        private List<string> MapQuiz2ToGenres(List<string> answers)
        {
            var genres = new List<string>();

            foreach (var ans in answers)
            {
                switch (ans)
                {
                    case "A":
                        genres.Add("Психологический роман");
                        break;
                    case "B":
                        genres.Add("Драма");
                        break;
                    case "C":
                        genres.Add("Роман");
                        break;
                    case "D":
                        genres.Add("Приключения");
                        break;
                    case "E":
                        genres.Add("Философская литература");
                        break;
                }
            }

            return genres;
        }

    }

    public class BookPreferences
    {
        public List<string> Author { get; set; } = new();
        public List<string> Genre { get; set; } = new();
        public List<string> Country { get; set; } = new();
        public List<int> Year { get; set; } = new();
        public List<int> Page_Count { get; set; } = new();
    }
}
