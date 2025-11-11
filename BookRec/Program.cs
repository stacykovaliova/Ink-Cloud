using Microsoft.EntityFrameworkCore;
using BookRec.Data;

var builder = WebApplication.CreateBuilder(args);

// Регистрация контекста базы данных
var connectionString = builder.Configuration.GetConnectionString("MySqlConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Добавляем поддержку кеша и сессий
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Добавляем Razor Pages
builder.Services.AddRazorPages();

var app = builder.Build();

// Конфигурация конвейера обработки запросов
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // сессии обязательно ДО авторизации
app.UseAuthorization();

app.MapRazorPages();

app.Run();
