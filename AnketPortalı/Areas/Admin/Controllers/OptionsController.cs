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
    public class OptionsController : Controller
    {
        private readonly OptionRepository _optionRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly IMapper _mapper;

        public OptionsController(OptionRepository optionRepository, QuestionRepository questionRepository, IMapper mapper)
        {
            _optionRepository = optionRepository;
            _questionRepository = questionRepository;
            _mapper = mapper;
        }

        // AJAX: Seçenek ekler, sayfa yenilenmez. JSON (ResultModel) döner.
        // JS'ten gelen questionId ve text alanları OptionModel'e otomatik dolar.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(OptionModel model)
        {
            if (!ModelState.IsValid)
                return Json(new ResultModel { Status = false, Message = "Seçenek metni boş olamaz." });

            if (_questionRepository.GetById(model.QuestionId) == null)
                return Json(new ResultModel { Status = false, Message = "Soru bulunamadı." });

            var option = _mapper.Map<Option>(model);   // OptionModel -> Option
            option.Text = option.Text.Trim();
            option.IsActive = true;
            _optionRepository.Add(option);
            _optionRepository.Save();   // Kaydedince option.Id dolar

            return Json(new ResultModel { Status = true, Message = "Seçenek eklendi.", Id = option.Id });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var option = _optionRepository.GetById(id);
            if (option == null) return NotFound();
            return View(_mapper.Map<OptionModel>(option));   // View'a entity değil model gider
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(OptionModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var option = _optionRepository.GetById(model.Id);
            if (option == null) return NotFound();

            _mapper.Map(model, option);   // formdaki değerleri mevcut kaydın üzerine kopyalar
            option.Text = option.Text.Trim();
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
