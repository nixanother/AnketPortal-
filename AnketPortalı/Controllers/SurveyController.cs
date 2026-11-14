using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortal.Controllers
{
    // Genel (ziyaretçi) arayüzü: aktif anketleri listeler, katılmayı ve sonuçları gösterir.
    // Anket yönetimi (ekle/düzenle/sil) Areas/Admin altındadır ve giriş gerektirir.
    public class SurveyController : Controller
    {
        private readonly IRepository<Survey> _surveyRepository;
        private readonly IRepository<Answer> _answerRepository;

        public SurveyController(IRepository<Survey> surveyRepository, IRepository<Answer> answerRepository)
        {
            _surveyRepository = surveyRepository;
            _answerRepository = answerRepository;
        }

        private Survey? GetSurveyWithDetails(int id)
        {
            return _surveyRepository.Query()
                .Include(s => s.Questions)
                    .ThenInclude(q => q.Options)
                .FirstOrDefault(s => s.Id == id);
        }

        // Sadece aktif anketler görünür
        public IActionResult Index()
        {
            var surveys = _surveyRepository.Query()
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.CreatedDate)
                .ToList();
            return View(surveys);
        }

        [HttpGet]
        public IActionResult Respond(int id)
        {
            var survey = GetSurveyWithDetails(id);
            if (survey == null) return NotFound();
            return View(survey);
        }

        // answers: soru Id'si -> seçilen seçenek Id'si (formdaki answers[5]=12 gibi)
        [HttpPost]
        public IActionResult Respond(int id, Dictionary<int, int> answers)
        {
            var survey = GetSurveyWithDetails(id);
            if (survey == null) return NotFound();
            if (!survey.IsActive) return RedirectToAction("Index");

            var validOptionIds = survey.Questions
                .SelectMany(q => q.Options)
                .Select(o => o.Id)
                .ToHashSet();

            foreach (var optionId in answers.Values)
            {
                if (validOptionIds.Contains(optionId))
                {
                    _answerRepository.Add(new Answer { OptionId = optionId });
                }
            }
            _answerRepository.Save();

            return RedirectToAction("Results", new { id });
        }

        public IActionResult Results(int id)
        {
            var survey = GetSurveyWithDetails(id);
            if (survey == null) return NotFound();

            var counts = _answerRepository.Query()
                .GroupBy(a => a.OptionId)
                .Select(g => new { OptionId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.OptionId, x => x.Count);

            ViewBag.Counts = counts;
            return View(survey);
        }
    }
}
