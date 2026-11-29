using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using AnketPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OptionsController : Controller
    {
        private readonly GenericRepository<Option> _optionRepository;
        private readonly GenericRepository<Question> _questionRepository;

        public OptionsController(GenericRepository<Option> optionRepository, GenericRepository<Question> questionRepository)
        {
            _optionRepository = optionRepository;
            _questionRepository = questionRepository;
        }

        // AJAX: Seçenek ekler, sayfa yenilenmez. JSON (ResultModel) döner.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int questionId, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return Json(new ResultModel { Status = false, Message = "Seçenek metni boş olamaz." });

            if (_questionRepository.GetById(questionId) == null)
                return Json(new ResultModel { Status = false, Message = "Soru bulunamadı." });

            var option = new Option { QuestionId = questionId, Text = text.Trim() };
            _optionRepository.Add(option);
            _optionRepository.Save();   // Kaydedince option.Id dolar

            return Json(new ResultModel { Status = true, Message = "Seçenek eklendi.", Id = option.Id });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var option = _optionRepository.GetById(id);
            if (option == null) return NotFound();
            return View(option);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, string text)
        {
            var option = _optionRepository.GetById(id);
            if (option == null) return NotFound();

            if (string.IsNullOrWhiteSpace(text))
            {
                ViewBag.Error = "Seçenek metni boş olamaz.";
                return View(option);
            }

            option.Text = text.Trim();
            _optionRepository.Update(option);
            _optionRepository.Save();

            var question = _questionRepository.GetById(option.QuestionId);
            return RedirectToAction("Details", "Surveys", new { id = question?.SurveyId });
        }

        // AJAX: Seçeneği siler. JSON döner.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (_optionRepository.GetById(id) == null)
                return Json(new ResultModel { Status = false, Message = "Seçenek bulunamadı." });

            _optionRepository.Delete(id);
            _optionRepository.Save();
            return Json(new ResultModel { Status = true, Message = "Seçenek silindi." });
        }
    }
}
