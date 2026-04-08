// File: Controllers/SkillController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.Interfaces.Repositories;
using Portfolio.Core;
using Portfolio.WebUI.ViewModels;

namespace Portfolio.WebUI.Controllers
{
    [Authorize]
    public class SkillController : Controller
    {
        private readonly IUnitOfWork _uow;

        public SkillController(IUnitOfWork uow) => _uow = uow;
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var items = await _uow.Skills.GetAll();
            return View(items);
        }

        public async Task<IActionResult> Details(int id)
        {
            var entity = await _uow.Skills.GetById(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        public IActionResult Create() => View(new SkillViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SkillViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var entity = new Skill
            {
                Name = vm.Name,
                Level = vm.Level,
                Category = vm.Category
            };

            await _uow.Skills.Add(entity);
            _uow.Complete();

            TempData["Success"] = "Skill created.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _uow.Skills.GetById(id);
            if (entity == null) return NotFound();

            var vm = new SkillViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Level = entity.Level,
                Category = entity.Category
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SkillViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var entity = await _uow.Skills.GetById(vm.Id);
            if (entity == null) return NotFound();

            entity.Name = vm.Name;
            entity.Level = vm.Level;
            entity.Category = vm.Category;

            _uow.Skills.Update(entity);
            _uow.Complete();

            TempData["Success"] = "Skill updated.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _uow.Skills.GetById(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _uow.Skills.GetById(id);
            if (entity == null) return NotFound();

            _uow.Skills.Remove(entity);
            _uow.Complete();

            TempData["Success"] = "Skill deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
