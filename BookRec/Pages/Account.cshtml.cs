using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BookRec.Models;
using BookRec.Data;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System.Linq;

namespace BookRec.Pages
{
    public class AccountModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Account> _passwordHasher;

        public AccountModel(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Account>();
        }

        [BindProperty]
        public string NewLogin { get; set; }

        [BindProperty]
        public string NewPassword { get; set; }

        public Account Account { get; set; }
        public string Message { get; set; }

        public async Task<IActionResult> OnGetAsync(string message)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToPage("/Authentication");

            Account = await _context.Account
                .Include(a => a.AccountAuthors).ThenInclude(aa => aa.Author)
                .Include(a => a.AccountGenres).ThenInclude(ag => ag.Genre)
                .Include(a => a.AccountCountries).ThenInclude(ac => ac.Country)
                .FirstOrDefaultAsync(a => a.Username == username);

            if (Account == null) return RedirectToPage("/Authentication");

            if (message == "login_success")
                Message = "Успешный вход";
            else if (message == "preferences_deleted")
                Message = "Предпочтения удалены";
            else if (message == "login_changed")
                Message = "Логин успешно изменён!";
            else if (message == "password_changed")
                Message = "Пароль успешно изменён!";


            return Page();
        }

        public async Task<IActionResult> OnPostChangeLoginAsync()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username)) return RedirectToPage("/Authentication");

            var user = await _context.Account.FirstOrDefaultAsync(a => a.Username == username);
            if (user != null && !string.IsNullOrWhiteSpace(NewLogin))
            {
                user.Username = NewLogin;
                await _context.SaveChangesAsync();
                HttpContext.Session.SetString("Username", NewLogin);
            }

            // Передаем сообщение как параметр
            return RedirectToPage(new { message = "login_changed" });
        }

        public async Task<IActionResult> OnPostChangePasswordAsync()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username)) return RedirectToPage("/Authentication");

            var user = await _context.Account.FirstOrDefaultAsync(a => a.Username == username);
            if (user != null && !string.IsNullOrWhiteSpace(NewPassword))
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, NewPassword);
                await _context.SaveChangesAsync();
            }

            // Передаем сообщение как параметр
            return RedirectToPage(new { message = "password_changed" });
        }

        public async Task<IActionResult> OnPostDeletePreferencesAsync()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToPage("/Authentication");

            var user = await _context.Account
                .Include(a => a.AccountGenres)
                .Include(a => a.AccountAuthors)
                .Include(a => a.AccountCountries)
                .FirstOrDefaultAsync(a => a.Username == username);

            if (user != null)
            {
                // Удаляем связи из таблиц
                if (user.AccountGenres?.Any() == true)
                    _context.GroupAccountGenre.RemoveRange(user.AccountGenres);

                if (user.AccountAuthors?.Any() == true)
                    _context.GroupAccountAuthor.RemoveRange(user.AccountAuthors);

                if (user.AccountCountries?.Any() == true)
                    _context.GroupAccountCountry.RemoveRange(user.AccountCountries);

                // Обнуляем дополнительные поля, если есть
                user.TimePeriod = null;
                user.MinPages = null;
                user.MaxPages = null;

                await _context.SaveChangesAsync();
            }

            // Перенаправляем с сообщением
            return RedirectToPage(new { message = "preferences_deleted" });
        }



        public IActionResult OnPostLogout()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Authentication");
        }
    }
}
