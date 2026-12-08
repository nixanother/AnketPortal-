using AnketPortal.Models;
using AnketPortal.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Areas.Admin.Controllers
{
    // Yönetim paneli: rol (yetki) listesi, rol ekleme ve silme.
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class RolesController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        // Sistemin çalışması için gerekli roller silinemez
        private static readonly string[] FixedRoles = { "Admin", "Uye" };

        public RolesController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager, IMapper mapper)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var roles = _roleManager.Roles.OrderBy(r => r.Name).ToList();
            var models = _mapper.Map<List<RoleModel>>(roles);   // AppRole listesi -> RoleModel listesi

            // Her rolde kaç kullanıcı var?
            foreach (var model in models)
                model.UserCount = (await _userManager.GetUsersInRoleAsync(model.Name)).Count;

            return View(models);
        }

        // AJAX: Yeni rol ekler. Rol Id'si string olduğu için cevap anonim JSON olarak döner.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RoleModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
                return Json(new { status = false, message = "Rol adı boş olamaz." });

            var role = new AppRole { Name = model.Name.Trim() };
            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
                return Json(new { status = false, message = result.Errors.First().Description });

            return Json(new { status = true, message = "Rol eklendi.", id = role.Id });
        }

        // AJAX: Rolü siler (sabit roller ve içinde kullanıcı olan roller silinemez)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
                return Json(new ResultModel { Status = false, Message = "Rol bulunamadı." });

            if (FixedRoles.Contains(role.Name))
                return Json(new ResultModel { Status = false, Message = role.Name + " rolü sistem için gerekli, silinemez." });

            if ((await _userManager.GetUsersInRoleAsync(role.Name!)).Any())
                return Json(new ResultModel { Status = false, Message = "Bu rolde kullanıcı var, önce rollerini değiştirin." });

            await _roleManager.DeleteAsync(role);
            return Json(new ResultModel { Status = true, Message = "Rol silindi." });
        }
    }
}
