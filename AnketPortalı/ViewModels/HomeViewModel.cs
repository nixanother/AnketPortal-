namespace AnketPortal.ViewModels
{
    // Ana sayfada gösterilen özet bilgiler
    public class HomeViewModel
    {
        public int ActiveSurveyCount { get; set; }
        public int AnswerCount { get; set; }
        public int UserCount { get; set; }
        public List<SurveyModel> LatestSurveys { get; set; } = new();
    }
}
