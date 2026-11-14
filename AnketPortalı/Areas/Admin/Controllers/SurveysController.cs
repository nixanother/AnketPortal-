using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using AnketPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnketPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SurveysController : Controller
    {
        private readonly IRepository<Survey> _surveyRepository;

        public SurveysController(IRepository<Survey> surveyRepository)
        {
            _surveyRepository = surveyRepository;
        }

        // ---------- Listeleme ----------
        public IActionResult Index()
        {
            var surveys = _surveyRepository.Query()
                .Include(s => s.Questions)
                .OrderByDescending(s => s.CreatedDate)
                .ToList();
            return View(surveys);
        }

        // ---------- Ekleme ----------
        [HttpGet]
        public IActionResult Create()
        {
            return View(new SurveyFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SurveyFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var survey = new Survey
            {
                Title = model.Title.Trim(),
                Description = model.Description?.Trim(),
                IsActive = model.IsActive
            };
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

            return View(new SurveyFormViewModel
            {
                Id = survey.Id,
                Title = survey.Title,
                Description = survey.Description,
                IsActive = survey.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, SurveyFormViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var survey = _surveyRepository.GetById(id);
            if (survey == null) return NotFound();

            survey.Title = model.Title.Trim();
            survey.Description = model.Description?.Trim();
            survey.IsActive = model.IsActive;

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
            return View(survey);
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
            var survey = _surveyRepository.Query()
                .Include(s => s.Questions)
                    .ThenInclude(q => q.Options)
                .FirstOrDefault(s => s.Id == id);

            if (survey == null) return NotFound();
            return View(survey);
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
