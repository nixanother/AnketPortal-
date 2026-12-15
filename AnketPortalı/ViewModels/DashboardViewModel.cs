namespace AnketPortal.ViewModels
{
    // Admin panelindeki özet sayfası için
    public class DashboardViewModel
    {
        public int SurveyCount { get; set; }
        public int ActiveSurveyCount { get; set; }
        public int QuestionCount { get; set; }
        public int AnswerCount { get; set; }
        public int UserCount { get; set; }
        public List<SurveyModel> LatestSurveys { get; set; } = new();
    }
}
