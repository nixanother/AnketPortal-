using AnketPortal.Models;
using AnketPortal.Models.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Controllers
{
    public class OptionController : Controller
    {
        private readonly IRepository<Option> _optionRepository;

        public OptionController(IRepository<Option> optionRepository)
        {
            _optionRepository = optionRepository;
        }

        [HttpPost]
        public IActionResult Add(int questionId, int surveyId, string text)
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                _optionRepository.Add(new Option { QuestionId = questionId, Text = text.Trim() });
                _optionRepository.Save();
            }
            return RedirectToAction("Details", "Survey", new { id = surveyId });
        }

        [HttpPost]
        public IActionResult Delete(int id, int surveyId)
        {
            _optionRepository.Delete(id);
            _optionRepository.Save();
            return RedirectToAction("Details", "Survey", new { id = surveyId });
        }
    }
}
