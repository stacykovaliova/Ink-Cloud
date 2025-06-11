using System.Configuration;
using Microsoft.EntityFrameworkCore;
using BookReс.Data;

var builder = WebApplication.CreateBuilder(args);

// Регистрация контекста базы данных
var connectionString = builder.Configuration.GetConnectionString("MySqlConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(connectionString));

// Добавляем поддержку кеша и сессий
builder.Services.AddDistributedMemoryCache(); // обязательно для сессий
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // время жизни сессии
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Добавляем Razor Pages
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Подключаем сессии перед авторизацией
app.UseSession();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
