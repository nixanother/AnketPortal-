using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortal.Controllers
{
    public class SurveyController : Controller
    {
        private readonly IRepository<Survey> _surveyRepository;
        private readonly IRepository<Answer> _answerRepository;

        public SurveyController(IRepository<Survey> surveyRepository, IRepository<Answer> answerRepository)
        {
            _surveyRepository = surveyRepository;
            _answerRepository = answerRepository;
        }

        // Soruları ve seçenekleri de getiren ortak sorgu (Include/ThenInclude)
        private Survey? GetSurveyWithDetails(int id)
        {
            return _surveyRepository.Query()
                .Include(s => s.Questions)
                    .ThenInclude(q => q.Options)
                .FirstOrDefault(s => s.Id == id);
        }

        // ---------- Listeleme ----------
        public IActionResult Index()
        {
            return View(_surveyRepository.GetAll());
        }

        // ---------- Ekleme ----------
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Survey survey)
        {
            if (ModelState.IsValid)
            {
                _surveyRepository.Add(survey);
                _surveyRepository.Save();
                return RedirectToAction("Details", new { id = survey.Id });
            }
            return View(survey);
        }

        // ---------- Düzenleme ----------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var survey = _surveyRepository.GetById(id);
            if (survey == null) return NotFound();
            return View(survey);
        }

        [HttpPost]
        public IActionResult Edit(int id, Survey survey)
        {
            if (id != survey.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                _surveyRepository.Update(survey);
                _surveyRepository.Save();
                return RedirectToAction("Index");
            }
            return View(survey);
        }

        // ---------- Silme ----------
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var survey = _surveyRepository.GetById(id);
            if (survey == null) return NotFound();
            return View(survey);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _surveyRepository.Delete(id);
            _surveyRepository.Save();
            return RedirectToAction("Index");
        }

        // ---------- Detay (soru ve seçenek yönetimi) ----------
        public IActionResult Details(int id)
        {
            var survey = GetSurveyWithDetails(id);
            if (survey == null) return NotFound();
            return View(survey);
        }

        // ---------- Ankete katılma ----------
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

            // Sadece bu ankete ait seçenekleri kabul et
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

        // ---------- Sonuçlar ----------
        public IActionResult Results(int id)
        {
            var survey = GetSurveyWithDetails(id);
            if (survey == null) return NotFound();

            // Seçenek Id'si -> kaç kişi seçmiş
            var counts = _answerRepository.Query()
                .GroupBy(a => a.OptionId)
                .Select(g => new { OptionId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.OptionId, x => x.Count);

            ViewBag.Counts = counts;
            return View(survey);
        }
    }
}
