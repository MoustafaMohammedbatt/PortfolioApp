// File: Controllers/ProjectController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.Interfaces.Repositories;
using Portfolio.Domain.Entities;
using Portfolio.WebUI.ViewModels;

namespace Portfolio.WebUI.Controllers
{
    [Authorize]
    public class ProjectController : Controller
    {
        private readonly IUnitOfWork _uow;
        private readonly IFileServices _file;

        // Note: The constructor assumes IUnitOfWork and IFileServices are registered as non-nullable services.
        public ProjectController(IUnitOfWork uow, IFileServices file)
        {
            _uow = uow;
            _file = file;
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var items = await _uow.Projects.GetAll();
            return View(items);
        }

        public async Task<IActionResult> Details(int id)
        {
            // The result of GetById might be null, which is handled by NotFound()
            var entity = await _uow.Projects.GetById(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        public IActionResult Create() => View(new ProjectViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var entity = new Project
            {
                Title = vm.Title,
                Description = vm.Description,
                GitHubUrl = vm.GitHubUrl,
                LiveDemoUrl = vm.LiveDemoUrl,
                CreatedAt = DateTime.UtcNow,
                // Initialize ImageUrl to non-null string to avoid potential NRE in entity class
                ImageUrl = string.Empty
            };

            // Safely upload and assign the result. Use the null-coalescing operator (??) 
            // if IFileServices.UploadImageAsync returns string?
            if (vm.ImageFile != null)
            {
                entity.ImageUrl = await _file.UploadImageAsync(vm.ImageFile, "Projects/Images") ?? string.Empty;
            }

            await _uow.Projects.Add(entity);
            _uow.Complete();

            TempData["Success"] = "Project created.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _uow.Projects.GetById(id);
            if (entity == null) return NotFound();

            var vm = new ProjectViewModel
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                GitHubUrl = entity.GitHubUrl,
                LiveDemoUrl = entity.LiveDemoUrl,
                // Assign existing URL (which might be null/empty string)
                ImageUrl = entity.ImageUrl
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProjectViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var entity = await _uow.Projects.GetById(vm.Id);
            if (entity == null) return NotFound();

            entity.Title = vm.Title;
            entity.Description = vm.Description;
            entity.GitHubUrl = vm.GitHubUrl;
            entity.LiveDemoUrl = vm.LiveDemoUrl;

            // Safely update image. UpdateImageAsync handles file deletion if vm.ImageFile is null and entity.ImageUrl exists.
            // Assuming UpdateImageAsync handles the case where vm.ImageFile is null (no new file uploaded)
            // and returns the existing URL if no change is made.
            if (vm.ImageFile != null)
            {
                // Passing the existing ImageUrl for deletion/replacement
                entity.ImageUrl = await _file.UpdateImageAsync(vm.ImageFile, entity.ImageUrl, "Projects/Images") ?? string.Empty;
            }
            // If vm.ImageFile is null, the existing entity.ImageUrl remains the same (as per view model initialization).

            _uow.Projects.Update(entity);
            _uow.Complete();

            TempData["Success"] = "Project updated.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _uow.Projects.GetById(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _uow.Projects.GetById(id);
            if (entity == null) return NotFound();

            // Corrected: Use await and check for non-null/non-empty string for deletion
            if (!string.IsNullOrEmpty(entity.ImageUrl))
            {
                // To delete, call UpdateImageAsync with null for the new file.
                // It's important to await this call or it might not complete before the program exits.
                await _file.UpdateImageAsync(null!, entity.ImageUrl, "Projects/Images");
            }

            _uow.Projects.Remove(entity);
            _uow.Complete();

            TempData["Success"] = "Project deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}