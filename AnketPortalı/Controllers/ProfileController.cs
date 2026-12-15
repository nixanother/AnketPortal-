using AnketPortal.Models;
using AnketPortal.Repositories;
using AnketPortal.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Controllers
{
    // Üyenin kendi profili: bilgilerini görme/güncelleme, şifre değiştirme,
    // katıldığı anketlerin listesi. Sadece giriş yapmış kullanıcılar girebilir.
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly AnswerRepository _answerRepository;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;   // wwwroot klasörünün yerini bulmak için

        public ProfileController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
                                 AnswerRepository answerRepository, IMapper mapper, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _answerRepository = answerRepository;
            _mapper = mapper;
            _env = env;
        }

        // Sayfada gösterilecek her şeyi tek modelde toplar
        private async Task<ProfileViewModel> BuildPage(AppUser user)
        {
            var info = _mapper.Map<UserModel>(user);                       // AppUser -> UserModel
            info.Role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? "";

            return new ProfileViewModel
            {
                Info = info,
                Edit = _mapper.Map<ProfileEditModel>(user),                   // formu mevcut bilgilerle doldurur
                AnsweredSurveys = _mapper.Map<List<SurveyModel>>(_answerRepository.GetAnsweredSurveys(user.Id))
            };
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);   // cookie'deki Id ile giriş yapan kullanıcıyı bulur
            if (user == null) return RedirectToAction("Login", "Account");
            return View(await BuildPage(user));
        }

        // ---------- Bilgilerimi güncelle ----------
        // Bind(Prefix = "Edit"): formdaki alanlar Edit.FullName, Edit.Email adında gelir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateInfo([Bind(Prefix = "Edit")] ProfileEditModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                var page = await BuildPage(user);
                page.Edit = model;
                return View("Index", page);
            }

            user.FullName = model.FullName.Trim();
            user.Email = model.Email.Trim();

            // Yeni fotoğraf seçildiyse wwwroot/userPhotos klasörüne kaydedilir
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
            }

            // UpdateAsync e-postanın başka hesapta kullanılıp kullanılmadığını da kontrol eder
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("Edit", error.Description);
                var page = await BuildPage(user);
                page.Edit = model;
                return View("Index", page);
            }

            // Cookie'deki ad soyad ve fotoğraf bilgisi yenilensin diye oturum tazelenir
            await _signInManager.RefreshSignInAsync(user);
            TempData["Mesaj"] = "Bilgileriniz güncellendi.";
            return RedirectToAction("Index");
        }

        // ---------- Şifre değiştir ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword([Bind(Prefix = "Password")] ChangePasswordModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View("Index", await BuildPage(user));

            // Identity mevcut şifreyi kontrol eder, doğruysa yenisini hash'leyip kaydeder
            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("Password", error.Description);
                return View("Index", await BuildPage(user));
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["Mesaj"] = "Şifreniz değiştirildi.";
            return RedirectToAction("Index");
        }
    }
}
