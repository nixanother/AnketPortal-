using System.Security.Claims;
using AnketPortal.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace AnketPortal.Helpers
{
    // Kullanıcı giriş yaptığında cookie'ye yazılacak bilgileri (claim) üretir.
    // Identity zaten Id, kullanıcı adı ve rolleri ekliyor; biz ek olarak
    // ad soyad ve fotoğrafı ekliyoruz ki layout'ta "Çıkış (Ad Soyad)" yazabilelim.
    public class AppClaimsFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
    {
        public AppClaimsFactory(UserManager<AppUser> userManager,
                                RoleManager<AppRole> roleManager,
                                IOptions<IdentityOptions> options)
            : base(userManager, roleManager, options)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim("FullName", user.FullName));
            identity.AddClaim(new Claim("PhotoUrl", user.PhotoUrl ?? ""));
            return identity;
        }
    }
}
