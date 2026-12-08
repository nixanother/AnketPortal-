using AnketPortal.Models;
using AnketPortal.ViewModels;
using AutoMapper;

namespace AnketPortal.Mapping
{
    // AutoMapper eşleştirmeleri: aynı isimli alanları otomatik kopyalar.
    // ReverseMap() sayesinde iki yönde de çalışır: Entity -> Model ve Model -> Entity
    // Her tablonun (Surveys, Questions, Options, Answers, Users) bir eşleştirmesi var.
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
            CreateMap<User, UserModel>().ReverseMap()
                .ForMember(dest => dest.Password, opt => opt.Ignore());   // şifre modelden asla gelmez

            // Kayıt formu -> User. Şifre burada kopyalanmaz, controller'da hash'lenip atanır.
            CreateMap<RegisterViewModel, User>()
                .ForMember(dest => dest.Password, opt => opt.Ignore());
        }
    }
}
