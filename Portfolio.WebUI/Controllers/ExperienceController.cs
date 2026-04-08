using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.Interfaces.Repositories;
using Portfolio.Domain.Entities;
using Portfolio.WebUI.ViewModels;

namespace Portfolio.WebUI.Controllers
{
    [Authorize]
    public class ExperienceController : Controller
    {
        private readonly IUnitOfWork _uow;
        private readonly IFileServices _file;

        public ExperienceController(IUnitOfWork uow, IFileServices file)
        {
            _uow = uow;
            _file = file;
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var items = await _uow.Experiences.GetAll();
            return View(items);
        }

        public async Task<IActionResult> Details(int id)
        {
            var entity = await _uow.Experiences.GetById(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        public IActionResult Create() => View(new ExperienceViewModel { StartDate = DateTime.Today });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExperienceViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var entity = new Experience
            {
                CompanyName = vm.CompanyName,
                Role = vm.Role,
                Description = vm.Description,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                // Initialize to string.Empty for non-nullable property
                CompanyLogoUrl = string.Empty
            };

            // FIX: Check for null on the IFormFile before calling the service.
            // FIX: Use ?? string.Empty to ensure the non-nullable CompanyLogoUrl is safely assigned.
            if (vm.CompanyLogoFile != null)
            {
                var logoUrl = await _file.UploadImageAsync(vm.CompanyLogoFile, "Experience/Logos");
                entity.CompanyLogoUrl = logoUrl ?? string.Empty;
            }

            await _uow.Experiences.Add(entity);
            _uow.Complete();

            TempData["Success"] = "Experience created.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _uow.Experiences.GetById(id);
            if (entity == null) return NotFound();

            var vm = new ExperienceViewModel
            {
                Id = entity.Id,
                CompanyName = entity.CompanyName,
                Role = entity.Role,
                Description = entity.Description,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                CompanyLogoUrl = entity.CompanyLogoUrl
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ExperienceViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var entity = await _uow.Experiences.GetById(vm.Id);
            if (entity == null) return NotFound();

            entity.CompanyName = vm.CompanyName;
            entity.Role = vm.Role;
            entity.Description = vm.Description;
            entity.StartDate = vm.StartDate;
            entity.EndDate = vm.EndDate;

            // FIX: Ensure the assignment uses ?? string.Empty for safe assignment to non-nullable property.
            entity.CompanyLogoUrl = await _file.UpdateImageAsync(vm.CompanyLogoFile!, entity.CompanyLogoUrl, "Experience/Logos") ?? string.Empty;

            _uow.Experiences.Update(entity);
            _uow.Complete();

            TempData["Success"] = "Experience updated.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _uow.Experiences.GetById(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _uow.Experiences.GetById(id);
            if (entity == null) return NotFound();

            // FIX: Add 'await' to the async method call to ensure file deletion completes.
            if (!string.IsNullOrEmpty(entity.CompanyLogoUrl))
            {
                // Passing null IFormFile tells UpdateImageAsync to delete the file.
                await _file.UpdateImageAsync(null!, entity.CompanyLogoUrl, "Experience/Logos");
            }

            _uow.Experiences.Remove(entity);
            _uow.Complete();

            TempData["Success"] = "Experience deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}