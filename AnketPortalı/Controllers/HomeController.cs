using AnketPortal.Models;
using AnketPortal.Repositories;
using AnketPortal.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AnketPortal.Controllers
{
    // Sitenin açılış sayfası: portal tanıtımı, sayılar ve son anketler
    public class HomeController : Controller
    {
        private readonly SurveyRepository _surveyRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public HomeController(SurveyRepository surveyRepository, AnswerRepository answerRepository,
                              UserManager<AppUser> userManager, IMapper mapper)
        {
            _surveyRepository = surveyRepository;
            _answerRepository = answerRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var activeSurveys = _surveyRepository.GetActiveSurveys();

            var model = new HomeViewModel
            {
                ActiveSurveyCount = activeSurveys.Count,
                AnswerCount = _answerRepository.Query().Count(),
                UserCount = _userManager.Users.Count(),
                LatestSurveys = _mapper.Map<List<SurveyModel>>(activeSurveys.Take(3).ToList())
            };
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
