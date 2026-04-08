// File: Controllers/EducationController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.Interfaces.Repositories;
using Portfolio.Core;
using Portfolio.WebUI.ViewModels;

namespace Portfolio.WebUI.Controllers
{
    [Authorize]
    public class EducationController : Controller
    {
        private readonly IUnitOfWork _uow;

        public EducationController(IUnitOfWork uow) => _uow = uow;

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var items = await _uow.Educations.GetAll();
            return View(items);
        }

        public async Task<IActionResult> Details(int id)
        {
            var entity = await _uow.Educations.GetById(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        public IActionResult Create() => View(new EducationViewModel { StartDate = DateTime.Today });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EducationViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var entity = new Education
            {
                Institution = vm.Institution,
                Degree = vm.Degree,
                FieldOfStudy = vm.FieldOfStudy,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate
            };

            await _uow.Educations.Add(entity);
            _uow.Complete();

            TempData["Success"] = "Education created.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _uow.Educations.GetById(id);
            if (entity == null) return NotFound();

            var vm = new EducationViewModel
            {
                Id = entity.Id,
                Institution = entity.Institution,
                Degree = entity.Degree,
                FieldOfStudy = entity.FieldOfStudy,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate ?? DateTime.MinValue // Fixes CS0266 and CS8629
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EducationViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var entity = await _uow.Educations.GetById(vm.Id);
            if (entity == null) return NotFound();

            entity.Institution = vm.Institution;
            entity.Degree = vm.Degree;
            entity.FieldOfStudy = vm.FieldOfStudy;
            entity.StartDate = vm.StartDate;
            entity.EndDate = vm.EndDate;

            _uow.Educations.Update(entity);
            _uow.Complete();

            TempData["Success"] = "Education updated.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _uow.Educations.GetById(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _uow.Educations.GetById(id);
            if (entity == null) return NotFound();

            _uow.Educations.Remove(entity);
            _uow.Complete();

            TempData["Success"] = "Education deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
