using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using AnketPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class QuestionsController : Controller
    {
        private readonly GenericRepository<Question> _questionRepository;

        public QuestionsController(GenericRepository<Question> questionRepository)
        {
            _questionRepository = questionRepository;
        }

        // AJAX: Soru ekler, sayfa yenilenmez. JSON (ResultModel) döner.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int surveyId, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return Json(new ResultModel { Status = false, Message = "Soru metni boş olamaz." });

            var question = new Question { SurveyId = surveyId, Text = text.Trim() };
            _questionRepository.Add(question);
            _questionRepository.Save();   // Kaydedince question.Id dolar

            return Json(new ResultModel { Status = true, Message = "Soru eklendi.", Id = question.Id });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var question = _questionRepository.GetById(id);
            if (question == null) return NotFound();
            return View(question);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, string text)
        {
            var question = _questionRepository.GetById(id);
            if (question == null) return NotFound();

            if (string.IsNullOrWhiteSpace(text))
            {
                ViewBag.Error = "Soru metni boş olamaz.";
                return View(question);
            }

            question.Text = text.Trim();
            _questionRepository.Update(question);
            _questionRepository.Save();
            return RedirectToAction("Details", "Surveys", new { id = question.SurveyId });
        }

        // AJAX: Soruyu (ve bağlı seçeneklerini) siler. JSON döner.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (_questionRepository.GetById(id) == null)
                return Json(new ResultModel { Status = false, Message = "Soru bulunamadı." });

            _questionRepository.Delete(id);
            _questionRepository.Save();
            return Json(new ResultModel { Status = true, Message = "Soru silindi." });
        }
    }
}
