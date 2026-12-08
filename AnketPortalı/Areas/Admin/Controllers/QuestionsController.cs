using AnketPortal.Models;
using AnketPortal.Repositories;
using AnketPortal.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class QuestionsController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly IMapper _mapper;

        public QuestionsController(QuestionRepository questionRepository, IMapper mapper)
        {
            _questionRepository = questionRepository;
            _mapper = mapper;
        }

        // AJAX: Soru ekler, sayfa yenilenmez. JSON (ResultModel) döner.
        // JS'ten gelen surveyId ve text alanları QuestionModel'e otomatik dolar.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(QuestionModel model)
        {
            if (!ModelState.IsValid)
                return Json(new ResultModel { Status = false, Message = "Soru metni boş olamaz." });

            var question = _mapper.Map<Question>(model);   // QuestionModel -> Question
            question.Text = question.Text.Trim();
            question.IsActive = true;
            _questionRepository.Add(question);
            _questionRepository.Save();   // Kaydedince question.Id dolar

            return Json(new ResultModel { Status = true, Message = "Soru eklendi.", Id = question.Id });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var question = _questionRepository.GetById(id);
            if (question == null) return NotFound();
            return View(_mapper.Map<QuestionModel>(question));   // View'a entity değil model gider
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(QuestionModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var question = _questionRepository.GetById(model.Id);
            if (question == null) return NotFound();

            _mapper.Map(model, question);   // formdaki değerleri mevcut kaydın üzerine kopyalar
            question.Text = question.Text.Trim();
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
