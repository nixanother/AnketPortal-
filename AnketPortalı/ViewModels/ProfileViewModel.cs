namespace AnketPortal.ViewModels
{
    // Profil sayfasının tamamı: kullanıcı bilgileri, iki form ve katıldığı anketler
    public class ProfileViewModel
    {
        public UserModel Info { get; set; } = new();
        public List<SurveyModel> AnsweredSurveys { get; set; } = new();
        public ProfileEditModel Edit { get; set; } = new();
        public ChangePasswordModel Password { get; set; } = new();
    }
}
