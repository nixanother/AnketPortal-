using System.Security.Claims;
using AnketPortal.Hubs;
using AnketPortal.Models;
using AnketPortal.Repositories;
using AnketPortal.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace AnketPortal.Controllers
{
    // Genel arayüz: aktif anketleri listeler, katılmayı ve sonuçları gösterir.
    // Anket yönetimi (ekle/düzenle/sil) Areas/Admin altındadır.
    public class SurveyController : Controller
    {
        private readonly SurveyRepository _surveyRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly IMapper _mapper;
        private readonly IHubContext<AnketHub> _anketHub;   // SignalR ile admin paneline mesaj göndermek için

        public SurveyController(SurveyRepository surveyRepository, AnswerRepository answerRepository,
                                IMapper mapper, IHubContext<AnketHub> anketHub)
        {
            _surveyRepository = surveyRepository;
            _answerRepository = answerRepository;
            _mapper = mapper;
            _anketHub = anketHub;
        }

        // Giriş yapan kullanıcının Id'si cookie'deki NameIdentifier claim'inden okunur
        // (Identity'de kullanıcı Id'si string'dir)
        private string CurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        // Herkes aktif anketleri görebilir
        public IActionResult Index()
        {
            var surveys = _surveyRepository.GetActiveSurveys();
            return View(_mapper.Map<List<SurveyModel>>(surveys));
        }

        // Ankete katılmak için giriş yapmak gerekir
        [Authorize]
        [HttpGet]
        public IActionResult Respond(int id)
        {
            var survey = _surveyRepository.GetWithDetails(id);
            if (survey == null) return NotFound();

            // Pasif ankete adres çubuğundan da girilemesin
            if (!survey.IsActive)
            {
                TempData["Mesaj"] = "Bu anket şu an aktif değil.";
                return RedirectToAction("Index");
            }

            if (_answerRepository.HasAnswered(id, CurrentUserId()))
            {
                TempData["Mesaj"] = "Bu anketi daha önce cevapladınız.";
                return RedirectToAction("Results", new { id });
            }
            return View(_mapper.Map<SurveyModel>(survey));
        }

        // answers: soru Id'si -> seçilen seçenek Id'si (formdaki answers[5]=12 gibi)
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Respond(int id, Dictionary<int, int> answers)
        {
            var survey = _surveyRepository.GetWithDetails(id);
            if (survey == null) return NotFound();
            if (!survey.IsActive) return RedirectToAction("Index");

            var userId = CurrentUserId();
            if (_answerRepository.HasAnswered(id, userId))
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
                    var model = new AnswerModel { OptionId = optionId, UserId = userId, IsActive = true };
                    _answerRepository.Add(_mapper.Map<Answer>(model));   // AnswerModel -> Answer
                }
            }
            _answerRepository.Save();

            // SignalR: admin paneli açıksa toplam cevap sayısı ve bildirim canlı güncellenir
            int answerCount = _answerRepository.Query().Count();
            var fullName = User.FindFirst("FullName")?.Value ?? User.Identity?.Name;
            await _anketHub.Clients.All.SendAsync("onAnswerAdd", answerCount, fullName, survey.Title);

            TempData["Mesaj"] = "Cevaplarınız kaydedildi, teşekkürler!";
            return RedirectToAction("Results", new { id });
        }

        public IActionResult Results(int id)
        {
            var survey = _surveyRepository.GetWithDetails(id);
            if (survey == null) return NotFound();

            var counts = _answerRepository.GetCountsByOption();

            ViewBag.Counts = counts;
            return View(_mapper.Map<SurveyModel>(survey));
        }
    }
}
