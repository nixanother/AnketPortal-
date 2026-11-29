using System.Security.Claims;
using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortal.Controllers
{
    // Genel arayüz: aktif anketleri listeler, katılmayı ve sonuçları gösterir.
    // Anket yönetimi (ekle/düzenle/sil) Areas/Admin altındadır.
    public class SurveyController : Controller
    {
        private readonly GenericRepository<Survey> _surveyRepository;
        private readonly GenericRepository<Answer> _answerRepository;

        public SurveyController(GenericRepository<Survey> surveyRepository, GenericRepository<Answer> answerRepository)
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

        // Giriş yapan kullanıcının Id'si cookie'deki NameIdentifier claim'inden okunur
        private int CurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // Bu kullanıcı bu anketi daha önce cevapladı mı?
        // Answer -> Option -> Question -> SurveyId zinciriyle kontrol edilir
        private bool HasAnswered(int surveyId, int userId)
        {
            return _answerRepository.Query()
                .Any(a => a.UserId == userId && a.Option!.Question!.SurveyId == surveyId);
        }

        // Herkes aktif anketleri görebilir
        public IActionResult Index()
        {
            var surveys = _surveyRepository.Query()
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.Created)
                .ToList();
            return View(surveys);
        }

        // Ankete katılmak için giriş yapmak gerekir
        [Authorize]
        [HttpGet]
        public IActionResult Respond(int id)
        {
            var survey = GetSurveyWithDetails(id);
            if (survey == null) return NotFound();

            if (HasAnswered(id, CurrentUserId()))
            {
                TempData["Mesaj"] = "Bu anketi daha önce cevapladınız.";
                return RedirectToAction("Results", new { id });
            }
            return View(survey);
        }

        // answers: soru Id'si -> seçilen seçenek Id'si (formdaki answers[5]=12 gibi)
        [Authorize]
        [HttpPost]
        public IActionResult Respond(int id, Dictionary<int, int> answers)
        {
            var survey = GetSurveyWithDetails(id);
            if (survey == null) return NotFound();
            if (!survey.IsActive) return RedirectToAction("Index");

            var userId = CurrentUserId();
            if (HasAnswered(id, userId))
            {
                TempData["Mesaj"] = "Bu anketi daha önce cevapladınız.";
                return RedirectToAction("Results", new { id });
            }

            var validOptionIds = survey.Questions
                .SelectMany(q => q.Options)
                .Select(o => o.Id)
                .ToHashSet();

            foreach (var optionId in answers.Values)
            {
                if (validOptionIds.Contains(optionId))
                {
                    _answerRepository.Add(new Answer { OptionId = optionId, UserId = userId });
                }
            }
            _answerRepository.Save();

            TempData["Mesaj"] = "Cevaplarınız kaydedildi, teşekkürler!";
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
