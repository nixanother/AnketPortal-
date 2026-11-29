using System.Security.Claims;
using AnketPortal.Helpers;
using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using AnketPortal.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Controllers
{
    public class AccountController : Controller
    {
        private readonly GenericRepository<User> _userRepository;
        private readonly IWebHostEnvironment _env;   // wwwroot klasörünün yerini bulmak için
        private readonly string _salt;               // appsettings.json'daki MD5Salt

        public AccountController(GenericRepository<User> userRepository, IConfiguration config, IWebHostEnvironment env)
        {
            _userRepository = userRepository;
            _env = env;
            _salt = config["AppSettings:MD5Salt"]!;
        }

        // ---------------- GİRİŞ ----------------

        [HttpGet, AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(model);

            // Pasif (IsActive = false) kullanıcılar giriş yapamaz
            var user = _userRepository.Query()
                .FirstOrDefault(u => u.UserName == model.UserName && u.IsActive);

            // Girilen şifre aynı salt ile hash'lenip DB'deki hash ile karşılaştırılır
            if (user == null || !PasswordHelper.Verify(model.Password, _salt, user.Password))
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            // Kimlik bilgileri (claim) oluşturulup cookie'ye yazılır
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim("FullName", user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("PhotoUrl", user.PhotoUrl ?? "")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = model.RememberMe });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            // Admin yönetim paneline, üye anket listesine gider
            if (user.Role == "Admin")
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            return RedirectToAction("Index", "Survey");
        }

        // ---------------- KAYIT ----------------

        [HttpGet, AllowAnonymous]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Aynı kullanıcı adı veya e-posta daha önce alınmış mı?
            if (_userRepository.Query().Any(u => u.UserName == model.UserName))
            {
                ModelState.AddModelError(nameof(model.UserName), "Bu kullanıcı adı alınmış.");
                return View(model);
            }
            if (_userRepository.Query().Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Bu e-posta ile kayıtlı bir hesap var.");
                return View(model);
            }

            // Fotoğraf seçildiyse wwwroot/userPhotos klasörüne benzersiz bir adla kaydedilir
            string? photoUrl = null;
            if (model.PhotoFile != null && model.PhotoFile.Length > 0)
            {
                var folder = Path.Combine(_env.WebRootPath, "userPhotos");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(model.PhotoFile.FileName);
                using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                await model.PhotoFile.CopyToAsync(stream);
                photoUrl = fileName;
            }

            var user = new User
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                Password = PasswordHelper.Hash(model.Password, _salt), // düz şifre değil, hash
                Role = "Uye",                                          // yeni kayıtlar her zaman Uye
                PhotoUrl = photoUrl
            };
            _userRepository.Add(user);
            _userRepository.Save();   // Created/Updated AppDbContext'te otomatik dolar

            TempData["Mesaj"] = "Kaydınız oluşturuldu, giriş yapabilirsiniz.";
            return RedirectToAction("Login");
        }

        // ---------------- ÇIKIŞ ----------------

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Survey");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
