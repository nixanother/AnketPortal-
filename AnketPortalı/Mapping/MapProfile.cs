using AnketPortal.Models;
using AnketPortal.ViewModels;
using AutoMapper;

namespace AnketPortal.Mapping
{
    // AutoMapper eşleştirmeleri: aynı isimli alanları otomatik kopyalar.
    // ReverseMap() sayesinde iki yönde de çalışır: Survey -> SurveyModel ve SurveyModel -> Survey
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Survey, SurveyModel>().ReverseMap();
        }
    }
}
