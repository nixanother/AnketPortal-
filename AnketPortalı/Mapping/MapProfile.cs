using AnketPortal.Models;
using AnketPortal.ViewModels;
using AutoMapper;

namespace AnketPortal.Mapping
{
    // AutoMapper eşleştirmeleri: aynı isimli alanları otomatik kopyalar.
    // ReverseMap() sayesinde iki yönde de çalışır: Entity -> Model ve Model -> Entity
    // Her tablonun bir eşleştirmesi var.
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            // Model -> Entity yönünde alt listeler (Questions, Options) kopyalanmaz,
            // böylece anket/soru düzenlenirken bağlı kayıtlar yanlışlıkla silinmez.
            CreateMap<Survey, SurveyModel>().ReverseMap()
                .ForMember(dest => dest.Questions, opt => opt.Ignore());
            CreateMap<Question, QuestionModel>().ReverseMap()
                .ForMember(dest => dest.Options, opt => opt.Ignore());
            CreateMap<Option, OptionModel>().ReverseMap();
            CreateMap<Answer, AnswerModel>().ReverseMap();

            // Identity tabloları
            CreateMap<AppUser, UserModel>();
            CreateMap<AppRole, RoleModel>();
            CreateMap<AppUser, ProfileEditModel>();   // profil düzenleme formunu doldurmak için

            // Kayıt formu -> AppUser (FullName, UserName, Email kopyalanır).
            // Şifre kopyalanmaz; UserManager.CreateAsync şifreyi kendisi hash'ler.
            CreateMap<RegisterViewModel, AppUser>();
        }
    }
}
