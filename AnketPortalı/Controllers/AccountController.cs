using AnketPortal.Hubs;
using AnketPortal.Models;
using AnketPortal.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace AnketPortal.Controllers
{
    // Giriş, kayıt ve çıkış işlemleri. Hepsini ASP.NET Identity yapar:
    // UserManager  -> kullanıcı oluşturma, bulma, rol ekleme
    // SignInManager -> giriş/çıkış (cookie oluşturma ve silme)
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;   // wwwroot klasörünün yerini bulmak için
        private readonly IHubContext<AnketHub> _anketHub;   // SignalR ile admin paneline mesaj göndermek için

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
                                 IMapper mapper, IWebHostEnvironment env, IHubContext<AnketHub> anketHub)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mapper = mapper;
            _env = env;
            _anketHub = anketHub;
        }

        // ---------------- GİRİŞ ----------------

        [HttpGet, AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost, AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            // Şifreyi kontrol eder, doğruysa cookie oluşturur.
            // lockoutOnFailure: true -> 3 hatalı denemede hesap 3 dakika kilitlenir
            var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme yapıldı. Hesap 3 dakika kilitlendi.");
                return View(model);
            }
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            // Admin yönetim paneline, üye anket listesine gider
            if (await _userManager.IsInRoleAsync(user, "Admin"))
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // FullName, UserName, Email AutoMapper ile kopyalanır (RegisterViewModel -> AppUser)
            var user = _mapper.Map<AppUser>(model);

            // Kullanıcıyı oluşturur. Şifreyi Identity kendisi hash'ler,
            // aynı kullanıcı adı / e-posta var mı diye de kendisi kontrol eder.
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            // Yeni kayıtlar her zaman "Uye" rolünde başlar
            await _userManager.AddToRoleAsync(user, "Uye");

            // Fotoğraf seçildiyse wwwroot/userPhotos klasörüne benzersiz bir adla kaydedilir
            if (model.PhotoFile != null && model.PhotoFile.Length > 0)
            {
                var folder = Path.Combine(_env.WebRootPath, "userPhotos");
                Directory.CreateDirectory(folder);
                var fileName = Guid.NewGuid() + Path.GetExtension(model.PhotoFile.FileName);
                using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
                {
                    await model.PhotoFile.CopyToAsync(stream);
                }
                user.PhotoUrl = fileName;
                await _userManager.UpdateAsync(user);
            }

            // SignalR: admin paneline "yeni üye" bildirimi ve güncel üye sayısı
            int userCount = _userManager.Users.Count();
            await _anketHub.Clients.All.SendAsync("onUserAdd", userCount, user.FullName);

            TempData["Mesaj"] = "Kaydınız oluşturuldu, giriş yapabilirsiniz.";
            return RedirectToAction("Login");
        }

        // ---------------- ÇIKIŞ ----------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Survey");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
