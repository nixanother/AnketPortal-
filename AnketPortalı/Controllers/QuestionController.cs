using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Controllers
{
    public class QuestionController : Controller
    {
        private readonly IRepository<Question> _questionRepository;

        public QuestionController(IRepository<Question> questionRepository)
        {
            _questionRepository = questionRepository;
        }

        [HttpPost]
        public IActionResult Add(int surveyId, string text)
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                _questionRepository.Add(new Question { SurveyId = surveyId, Text = text.Trim() });
                _questionRepository.Save();
            }
            return RedirectToAction("Details", "Survey", new { id = surveyId });
        }

        [HttpPost]
        public IActionResult Delete(int id, int surveyId)
        {
            _questionRepository.Delete(id);
            _questionRepository.Save();
            return RedirectToAction("Details", "Survey", new { id = surveyId });
        }
    }
}
