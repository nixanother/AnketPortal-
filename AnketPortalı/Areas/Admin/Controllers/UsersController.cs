using AnketPortal.Models;
using AnketPortal.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Areas.Admin.Controllers
{
    // Yönetim paneli: kullanıcıları listeler ve rollerini (yetkilerini) değiştirir.
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IMapper _mapper;

        public UsersController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.OrderBy(u => u.UserName).ToList();

            var models = new List<UserModel>();
            foreach (var user in users)
            {
                var model = _mapper.Map<UserModel>(user);                  // AppUser -> UserModel
                var roles = await _userManager.GetRolesAsync(user);         // kullanıcının rolleri
                model.Role = roles.FirstOrDefault() ?? "";
                models.Add(model);
            }

            // Açılır listede gösterilecek roller
            ViewBag.Roles = _roleManager.Roles.OrderBy(r => r.Name).Select(r => r.Name).ToList();
            return View(models);
        }

        // AJAX: Kullanıcının rolünü değiştirir. JSON (ResultModel) döner.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(string id, string role)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return Json(new ResultModel { Status = false, Message = "Kullanıcı bulunamadı." });

            if (!await _roleManager.RoleExistsAsync(role))
                return Json(new ResultModel { Status = false, Message = "Böyle bir rol yok." });

            // Yönetici kendi yetkisini yanlışlıkla kaldırıp panele erişimini kaybetmesin
            if (user.Id == _userManager.GetUserId(User) && role != "Admin")
                return Json(new ResultModel { Status = false, Message = "Kendi yönetici yetkinizi kaldıramazsınız." });

            // Eski rolleri silip yenisini ekler (her kullanıcının tek rolü olsun)
            var oldRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, oldRoles);
            await _userManager.AddToRoleAsync(user, role);

            // Kullanıcı yeni yetkisini bir sonraki girişinde alır
            return Json(new ResultModel { Status = true, Message = user.UserName + " kullanıcısının rolü " + role + " yapıldı." });
        }
    }
}
