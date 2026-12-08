using AnketPortal.Models;
using AnketPortal.Repositories;
using AnketPortal.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SurveysController : Controller
    {
        private readonly SurveyRepository _surveyRepository;
        private readonly IMapper _mapper;   // Survey <-> SurveyModel dönüşümü için

        public SurveysController(SurveyRepository surveyRepository, IMapper mapper)
        {
            _surveyRepository = surveyRepository;
            _mapper = mapper;
        }

        // ---------- Listeleme ----------
        public IActionResult Index()
        {
            var surveys = _surveyRepository.Query()
                .Include(s => s.Questions)
                .OrderByDescending(s => s.Created)
                .ToList();
            return View(_mapper.Map<List<SurveyModel>>(surveys));   // Survey listesi -> SurveyModel listesi
        }

        // ---------- Ekleme ----------
        [HttpGet]
        public IActionResult Create()
        {
            return View(new SurveyModel { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SurveyModel model)
        {
            if (!ModelState.IsValid) return View(model);

            model.Title = model.Title.Trim();
            model.Description = model.Description?.Trim();

            // AutoMapper: SurveyModel -> Survey (aynı isimli alanlar kopyalanır)
            var survey = _mapper.Map<Survey>(model);
            _surveyRepository.Add(survey);
            _surveyRepository.Save();

            // Anket oluşturulunca soru eklemek için detay sayfasına gidilir
            return RedirectToAction("Details", new { id = survey.Id });
        }

        // ---------- Düzenleme ----------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var survey = _surveyRepository.GetById(id);
            if (survey == null) return NotFound();

            // AutoMapper: Survey -> SurveyModel
            return View(_mapper.Map<SurveyModel>(survey));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, SurveyModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var survey = _surveyRepository.GetById(id);
            if (survey == null) return NotFound();

            model.Title = model.Title.Trim();
            model.Description = model.Description?.Trim();

            // Formdan gelen değerleri mevcut kaydın üzerine kopyalar.
            // (Created tarihi AppDbContext'te korunur, Updated otomatik dolar.)
            _mapper.Map(model, survey);

            _surveyRepository.Update(survey);
            _surveyRepository.Save();
            return RedirectToAction("Index");
        }

        // ---------- Silme ----------
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var survey = _surveyRepository.GetById(id);
            if (survey == null) return NotFound();
            return View(_mapper.Map<SurveyModel>(survey));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _surveyRepository.Delete(id);
            _surveyRepository.Save();
            return RedirectToAction("Index");
        }

        // ---------- Detay: soru ve seçenekler ----------
        public IActionResult Details(int id)
        {
            var survey = _surveyRepository.GetWithDetails(id);

            if (survey == null) return NotFound();
            // Sorular ve seçenekler de QuestionModel / OptionModel'e dönüşür
            return View(_mapper.Map<SurveyModel>(survey));
        }

        // ---------- AJAX: sayfayı yenilemeden aktif/pasif değiştirir ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleActive(int id)
        {
            var survey = _surveyRepository.GetById(id);
            if (survey == null) return NotFound();

            survey.IsActive = !survey.IsActive;
            _surveyRepository.Update(survey);
            _surveyRepository.Save();

            return Json(new { isActive = survey.IsActive });
        }
    }
}
