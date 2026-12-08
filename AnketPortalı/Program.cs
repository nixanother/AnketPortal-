using AnketPortal.Helpers;
using AnketPortal.Models;
using AnketPortal.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
    sqlServerOptionsAction: sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();
    }));
// Repository'ler: ortak GenericRepository + her tablonun kendi repository'si
builder.Services.AddScoped(typeof(GenericRepository<>));
builder.Services.AddScoped<SurveyRepository>();
builder.Services.AddScoped<QuestionRepository>();
builder.Services.AddScoped<OptionRepository>();
builder.Services.AddScoped<AnswerRepository>();
builder.Services.AddScoped<UserRepository>();

// AutoMapper: Mapping/MapProfile.cs içindeki eşleştirmeleri bulup kaydeder
builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

// Cookie tabanlı oturum açma ve yetkilendirme
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Cookie.HttpOnly = true;
        options.SlidingExpiration = true; // kullanıcı siteyi kullandıkça süre yenilenir
    });

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Açılışta bekleyen migration'ları uygular ve ilk yönetici hesabını oluşturur
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Users.Any(u => u.Role == "Admin"))
    {
        // Şifre MD5 + salt ile hash'lenir; salt appsettings.json'dan okunur
        var salt = builder.Configuration["AppSettings:MD5Salt"]!;
        db.Users.Add(new User
        {
            FullName = "Site Yoneticisi",
            UserName = "admin",
            Email = "admin@anketportali.com",
            Password = PasswordHelper.Hash("Admin123!", salt),
            Role = "Admin"
        });
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Sıra önemli: önce kimlik doğrulama, sonra yetkilendirme
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Yönetici paneli: /Admin/...
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

// Genel arayüz: açılışta anket listesi
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Survey}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
