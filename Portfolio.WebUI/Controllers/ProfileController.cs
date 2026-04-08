using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.Interfaces.Repositories;
using Portfolio.Domain.Entities;
using Portfolio.WebUI.ViewModels;

namespace Portfolio.WebUI.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileServices _file;

        public ProfileController(IUnitOfWork unitOfWork, IFileServices file)
        {
            _unitOfWork = unitOfWork;
            _file = file;
        }

        // ================= LIST =================
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var data = await _unitOfWork.Profiles.GetAll();
            return View(data);
        }

        // ================= CREATE PROFILE FROM INDEX =================
        [HttpPost]
        public async Task<IActionResult> CreateInIndex(ProfileViewModel model)
        {
            var data = await _unitOfWork.Profiles.GetAll();
            var exists = data.FirstOrDefault();

            // لو عنده بروفايل بالفعل ارجع للصفحة
            if (exists != null)
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
            {
                // نرجّع نفس البيانات علشان الفورم يظهر Errors
                ViewBag.ShowForm = true;
                return View("Index", data);
            }

            var profile = new Profiles
            {
                FullName = model.FullName,
                Title = model.Title,
                Bio = model.Bio,
                Email = model.Email,
                Phone = model.Phone,
                Location = model.Location,
                LinkedInUrl = model.LinkedInUrl,
                GitHubUrl = model.GitHubUrl
            };

            // Upload Image
            if (model.ImageFile != null)
            {
                var imageUrl = await _file.UploadImageAsync(model.ImageFile);
                profile.ImageUrl = imageUrl ?? string.Empty;
            }

            // Upload CV
            if (model.CvFile != null)
            {
                var cvUrl = await _file.UploadCvAsync(model.CvFile);
                profile.CvUrl = cvUrl ?? string.Empty;
            }

            await _unitOfWork.Profiles.Add(profile);
            _unitOfWork.Complete();

            TempData["Success"] = "Profile Created Successfully!";
            return RedirectToAction("Index");
        }
    


// ================= CREATE GET =================
public IActionResult Create()
        {
            return View();
        }

        // ================= CREATE POST =================
        [HttpPost]
        public async Task<IActionResult> Create(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var profile = new Profiles
            {
                FullName = model.FullName,
                Title = model.Title,
                Bio = model.Bio,
                Email = model.Email,
                Phone = model.Phone,
                Location = model.Location,
                LinkedInUrl = model.LinkedInUrl,
                GitHubUrl = model.GitHubUrl
            };

            // Upload Image
            if (model.ImageFile != null)
            {
                var imageUrl = await _file.UploadImageAsync(model.ImageFile);
                profile.ImageUrl = imageUrl ?? string.Empty;
            }

            // Upload CV
            if (model.CvFile != null)
            {
                var cvUrl = await _file.UploadCvAsync(model.CvFile);
                profile.CvUrl = cvUrl ?? string.Empty;
            }

            await _unitOfWork.Profiles.Add(profile);
            _unitOfWork.Complete();

            return RedirectToAction("Index");
        }

        // ================= EDIT GET =================
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _unitOfWork.Profiles.GetById(id);
            if (entity == null) return NotFound();

            var model = new ProfileViewModel
            {
                Id = entity.Id,
                FullName = entity.FullName,
                Title = entity.Title,
                Bio = entity.Bio,
                Email = entity.Email,
                Phone = entity.Phone,
                Location = entity.Location,
                LinkedInUrl = entity.LinkedInUrl,
                GitHubUrl = entity.GitHubUrl,
                ImageUrl = entity.ImageUrl,
                CvUrl = entity.CvUrl
            };

            return View(model);
        }

        // ================= EDIT POST =================
        [HttpPost]
        public async Task<IActionResult> Edit(ProfileViewModel model)
        {
            var entity = await _unitOfWork.Profiles.GetById(model.Id);
            if (entity == null) return NotFound();

            entity.FullName = model.FullName;
            entity.Title = model.Title;
            entity.Bio = model.Bio;
            entity.Email = model.Email;
            entity.Phone = model.Phone;
            entity.Location = model.Location;
            entity.LinkedInUrl = model.LinkedInUrl;
            entity.GitHubUrl = model.GitHubUrl;

            // Update Image
            if (model.ImageFile != null)
            {
                var updatedImageUrl = await _file.UpdateImageAsync(model.ImageFile, entity.ImageUrl) ?? string.Empty;
                entity.ImageUrl = updatedImageUrl;
            }

            // Update CV
            if (model.CvFile != null)
            {
                var updatedCvUrl = await _file.UpdateCvAsync(model.CvFile, entity.CvUrl) ?? string.Empty;
                entity.CvUrl = updatedCvUrl;
            }

            _unitOfWork.Profiles.Update(entity);
            _unitOfWork.Complete();

            return RedirectToAction("Index");
        }

      
    }
}
