using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OptionsController : Controller
    {
        private readonly IRepository<Option> _optionRepository;
        private readonly IRepository<Question> _questionRepository;

        public OptionsController(IRepository<Option> optionRepository, IRepository<Question> questionRepository)
        {
            _optionRepository = optionRepository;
            _questionRepository = questionRepository;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int questionId, int surveyId, string text)
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                _optionRepository.Add(new Option { QuestionId = questionId, Text = text.Trim() });
                _optionRepository.Save();
            }
            return RedirectToAction("Details", "Surveys", new { id = surveyId });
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, int surveyId)
        {
            _optionRepository.Delete(id);
            _optionRepository.Save();
            return RedirectToAction("Details", "Surveys", new { id = surveyId });
        }
    }
}
