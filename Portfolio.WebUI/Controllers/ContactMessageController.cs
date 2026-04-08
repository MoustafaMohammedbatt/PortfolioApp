using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.Interfaces.Repositories;
using Portfolio.Application.Interfaces.Services;
using Portfolio.WebUI.Models;
using Portfolio.WebUI.ViewModels;

namespace Portfolio.WebUI.Controllers
{
    public class ContactController : Controller
    {
        private readonly IUnitOfWork _uow;
        private readonly IEmailService _email;

        public ContactController(IUnitOfWork uow , IEmailService email)
        {
            _uow = uow;
            _email = email;
        }

        // Public contact form
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ContactMessageViewModel());
        }

    
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminDashboard vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var entity = new ContactMessage
            {
                Name = vm.MessageForm!.Name,
                Email = vm.MessageForm!.Email,
                Subject = vm.MessageForm!.Subject,
                Message = vm.MessageForm!.Message,
                SentAt = DateTime.UtcNow
            };

            await _uow.Contacts.Add(entity);
            _uow.Complete();

            // 🔥 send notification email
            var body = $@"
        <h3>📩 New Portfolio Message Received</h3>
        <p><strong>Name:</strong> {entity.Name}</p>
        <p><strong>Email:</strong> {entity.Email}</p>
        <p><strong>Subject:</strong> {entity.Subject}</p>
        <p><strong>Message:</strong></p>
        <p>{entity.Message}</p>
        <p><em>Sent at: {entity.SentAt}</em></p>
    ";

            await _email.SendAsync("New Contact Message Received", body);

            TempData["Success"] = "Your message has been sent. Thank you!";
            return RedirectToAction(nameof(ThankYou));
        }


        // Simple thank you page
        public IActionResult ThankYou()
        {
            return View();
        }

        // --------------------- Admin section ---------------------
        // List (admin)
        public async Task<IActionResult> Index()
        {
            var items = await _uow.Contacts.GetAll();

            // CORRECTED: Project (map) the entities to ViewModels before passing them to the Index view.
            var viewModels = items
                .OrderByDescending(x => x.SentAt) // order by newest first
                .Select(e => new ContactMessageViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Subject = e.Subject,
                    Message = e.Message,
                    SentAt = e.SentAt
                });

            return View(viewModels);
        }

        // Details (admin)
        public async Task<IActionResult> Details(int id)
        {
            var entity = await _uow.Contacts.GetById(id);
            if (entity == null) return NotFound();

            var vm = new ContactMessageViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                Subject = entity.Subject,
                Message = entity.Message,
                SentAt = entity.SentAt
            };

            return View(vm);
        }

        // Delete (confirmation page)
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _uow.Contacts.GetById(id);
            if (entity == null) return NotFound();

            var vm = new ContactMessageViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                Subject = entity.Subject,
                Message = entity.Message,
                SentAt = entity.SentAt
            };

            return View(vm);
        }

        // Delete confirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _uow.Contacts.GetById(id);
            if (entity == null) return NotFound();

            _uow.Contacts.Remove(entity);
            _uow.Complete();

            TempData["Success"] = "Message deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}