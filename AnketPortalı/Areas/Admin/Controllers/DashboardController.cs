using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using AnketPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IRepository<Survey> _surveyRepository;
        private readonly IRepository<Question> _questionRepository;
        private readonly IRepository<Answer> _answerRepository;

        public DashboardController(
            IRepository<Survey> surveyRepository,
            IRepository<Question> questionRepository,
            IRepository<Answer> answerRepository)
        {
            _surveyRepository = surveyRepository;
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                SurveyCount = _surveyRepository.Query().Count(),
                ActiveSurveyCount = _surveyRepository.Query().Count(s => s.IsActive),
                QuestionCount = _questionRepository.Query().Count(),
                AnswerCount = _answerRepository.Query().Count(),
                LatestSurveys = _surveyRepository.Query()
                    .OrderByDescending(s => s.CreatedDate)
                    .Take(5)
                    .ToList()
            };
            return View(model);
        }
    }
}
