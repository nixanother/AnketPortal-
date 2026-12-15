using AnketPortal.Models;
using AnketPortal.Repositories;
using AnketPortal.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly SurveyRepository _surveyRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;

        public DashboardController(
            SurveyRepository surveyRepository,
            QuestionRepository questionRepository,
            AnswerRepository answerRepository,
            IMapper mapper,
            UserManager<AppUser> userManager)
        {
            _surveyRepository = surveyRepository;
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _mapper = mapper;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                SurveyCount = _surveyRepository.Query().Count(),
                ActiveSurveyCount = _surveyRepository.Query().Count(s => s.IsActive),
                QuestionCount = _questionRepository.Query().Count(),
                AnswerCount = _answerRepository.Query().Count(),
                UserCount = _userManager.Users.Count(),
                LatestSurveys = _mapper.Map<List<SurveyModel>>(_surveyRepository.GetLatest(5))
            };
            return View(model);
        }
    }
}
