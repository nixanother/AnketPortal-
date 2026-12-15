using AnketPortal.Helpers;
using AnketPortal.Hubs;
using AnketPortal.Models;
using AnketPortal.Repositories;
using Microsoft.AspNetCore.Identity;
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
// (Kullanıcı işlemlerini artık Identity'nin UserManager'ı yapıyor)
builder.Services.AddScoped(typeof(GenericRepository<>));
builder.Services.AddScoped<SurveyRepository>();
builder.Services.AddScoped<QuestionRepository>();
builder.Services.AddScoped<OptionRepository>();
builder.Services.AddScoped<AnswerRepository>();

// AutoMapper: Mapping/MapProfile.cs içindeki eşleştirmeleri bulup kaydeder
builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

// ASP.NET Identity üyelik sistemi
builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    options.User.RequireUniqueEmail = true;          // aynı e-postayla iki hesap olmaz
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false; // ! ? gibi işaret zorunlu değil
    options.Lockout.MaxFailedAccessAttempts = 3;     // 3 hatalı denemede hesap kilitlenir
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3);
})
.AddEntityFrameworkStores<AppDbContext>()             // kullanıcılar bizim veritabanımızda tutulur
.AddDefaultTokenProviders()
.AddErrorDescriber<TurkishIdentityErrors>()           // Türkçe hata mesajları
.AddClaimsPrincipalFactory<AppClaimsFactory>();       // cookie'ye ad soyad ve fotoğrafı ekler

// Identity'nin kullandığı oturum cookie'si
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "AnketPortalCookie";
    options.Cookie.HttpOnly = true;
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true; // kullanıcı siteyi kullandıkça süre yenilenir
});

// Add services to the container.
builder.Services.AddControllersWithViews();

// SignalR: yönetim paneline canlı (sayfa yenilemeden) bildirim göndermek için
builder.Services.AddSignalR();

var app = builder.Build();

// Açılışta bekleyen migration'ları uygular, rolleri ve ilk yönetici hesabını oluşturur
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

    // Roller yoksa oluşturulur
    foreach (var roleName in new[] { "Admin", "Uye" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
            await roleManager.CreateAsync(new AppRole { Name = roleName });
    }

    // Yönetici hesabı yoksa oluşturulur (şifreyi Identity kendisi hash'ler)
    if (await userManager.FindByNameAsync("admin") == null)
    {
        var admin = new AppUser
        {
            FullName = "Site Yoneticisi",
            UserName = "admin",
            Email = "admin@anketportali.com",
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(admin, "Admin123!");
        if (result.Succeeded)
            await userManager.AddToRoleAsync(admin, "Admin");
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

// SignalR bağlantı adresi: tarayıcı buraya bağlanır
app.MapHub<AnketHub>("/anket-hub");

app.Run();
