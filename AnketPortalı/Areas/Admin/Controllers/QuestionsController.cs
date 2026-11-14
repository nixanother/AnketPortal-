using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class QuestionsController : Controller
    {
        private readonly IRepository<Question> _questionRepository;

        public QuestionsController(IRepository<Question> questionRepository)
        {
            _questionRepository = questionRepository;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int surveyId, string text)
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                _questionRepository.Add(new Question { SurveyId = surveyId, Text = text.Trim() });
                _questionRepository.Save();
            }
            return RedirectToAction("Details", "Surveys", new { id = surveyId });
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, int surveyId)
        {
            _questionRepository.Delete(id);
            _questionRepository.Save();
            return RedirectToAction("Details", "Surveys", new { id = surveyId });
        }
    }
}
