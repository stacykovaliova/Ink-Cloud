using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BookRec.Models;
using BookReс.Data;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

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

        public string Username { get; set; }
        public string Message { get; set; }

        public async Task<IActionResult> OnGetAsync(string message)
        {
            Username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(Username))
            {
                return RedirectToPage("/Authentication");
            }

            if (message == "login_success")
            {
                Message = "Успешный вход";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostChangeLoginAsync()
        {
            var currentUsername = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(currentUsername)) return RedirectToPage("/Authentication");

            var user = await _context.Accounts.FirstOrDefaultAsync(u => u.Username == currentUsername);
            if (user != null && !string.IsNullOrWhiteSpace(NewLogin))
            {
                user.Username = NewLogin;
                await _context.SaveChangesAsync();

                HttpContext.Session.SetString("Username", NewLogin); // обновляем сессию
                Message = "Логин успешно изменён!";
            }

            Username = HttpContext.Session.GetString("Username");
            return Page();
        }

        public async Task<IActionResult> OnPostChangePasswordAsync()
        {
            var currentUsername = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(currentUsername)) return RedirectToPage("/Authentication");

            var user = await _context.Accounts.FirstOrDefaultAsync(u => u.Username == currentUsername);
            if (user != null && !string.IsNullOrWhiteSpace(NewPassword))
            {
                user.Password = _passwordHasher.HashPassword(user, NewPassword);
                await _context.SaveChangesAsync();

                Message = "Пароль успешно изменён!";
            }

            Username = HttpContext.Session.GetString("Username");
            return Page();
        }

        public IActionResult OnPostLogout()
        {
            HttpContext.Session.Clear(); // очищаем сессию
            return RedirectToPage("/Authentication");
        }
    }
}
