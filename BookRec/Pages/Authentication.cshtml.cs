using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BookRec.Models;
using BookReс.Data;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace BookRec.Pages
{
    public class AuthenticationModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Account> _passwordHasher;

        public AuthenticationModel(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Account>();
        }

        [BindProperty]
        public LoginModel LoginData { get; set; }

        [BindProperty]
        public RegisterModel RegisterData { get; set; }

        public string ErrorMessage { get; set; }
        public string RegisterErrorMessage { get; set; }
        public string RegisterSuccessMessage { get; set; }

        public void OnGet() { }

        // Авторизация
        public async Task<IActionResult> OnPostLoginAsync()
        {
            var user = await _context.Accounts.FirstOrDefaultAsync(u => u.Username == LoginData.Username);

            if (user != null)
            {
                var result = _passwordHasher.VerifyHashedPassword(user, user.Password, LoginData.Password);
                if (result == PasswordVerificationResult.Success)
                {
                    // Сохраняем в сессию имя пользователя
                    HttpContext.Session.SetString("Username", user.Username);
                    return RedirectToPage("/Account", new { message = "login_success" });
                }
            }

            ErrorMessage = "Неверный логин или пароль";
            return Page();
        }

        // Регистрация
        public async Task<IActionResult> OnPostRegisterAsync()
        {
            var existingUser = await _context.Accounts.FirstOrDefaultAsync(u => u.Username == RegisterData.Username);
            if (existingUser != null)
            {
                RegisterErrorMessage = "Пользователь с таким логином уже существует";
                return Page();
            }

            var newAccount = new Account
            {
                Username = RegisterData.Username
            };
            newAccount.Password = _passwordHasher.HashPassword(newAccount, RegisterData.Password);

            _context.Accounts.Add(newAccount);
            await _context.SaveChangesAsync();

            RegisterSuccessMessage = "Успешная регистрация! Теперь вы можете войти.";
            return Page();
        }
    }

    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class RegisterModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
