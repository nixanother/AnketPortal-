using System.ComponentModel.DataAnnotations;

namespace AnketPortal.ViewModels
{
    // Yönetim panelindeki rol listesi ve rol ekleme için.
    public class RoleModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Rol adı boş olamaz.")]
        [StringLength(50)]
        [Display(Name = "Rol Adı")]
        public string Name { get; set; } = string.Empty;

        // Bu roldeki kullanıcı sayısı (controller'da hesaplanır)
        public int UserCount { get; set; }
    }
}
