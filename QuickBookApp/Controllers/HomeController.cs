using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuickBookApp.Models;
using QuickBookApp.Services;
using QuickBookApp.Services.Interfaces.ISpaceService;
using QuickBookApp.ViewModel;
using System.Diagnostics;

namespace QuickBookApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISpaceService _spaceService;

        public HomeController(ISpaceService spaceService)
        {
            _spaceService = spaceService;
        }
        public async Task<IActionResult> Index()
        {
            var spaces = await _spaceService.GetAllAsync();

            var topSpaces = spaces
                .OrderByDescending(x => x.PricePerHour) 
                .Take(5)
                .ToList();

            var model = new HomeVM
            {
                TopSpaces = topSpaces
            };

            return View(model);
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
