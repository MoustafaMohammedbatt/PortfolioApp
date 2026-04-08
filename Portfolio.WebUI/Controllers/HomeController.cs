using Microsoft.AspNetCore.Mvc;
using Portfolio.Application.Interfaces.Repositories;
using Portfolio.WebUI.Models;
using Portfolio.WebUI.ViewModels;
using System.Diagnostics;

namespace Portfolio.WebUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _uow;

        public HomeController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IActionResult> Index()
        {
            var allMessages = await _uow.Contacts.GetAll();

            ViewBag.TotalMessages = allMessages?.Count() ?? 0;


            var dashboard = new AdminDashboard
            {
                TotalMessages = allMessages?.Count() ?? 0,
                ContactMessages = allMessages!
                    .OrderByDescending(x => x.SentAt)
                    .Take(10)
                    .Select(e => new ContactMessageViewModel
                    {
                        Id = e.Id,
                        Name = e.Name,
                        Email = e.Email,
                        Subject = e.Subject,
                        Message = e.Message,
                        SentAt = e.SentAt
                    })
                    .ToList()
            };

            return View(dashboard);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
