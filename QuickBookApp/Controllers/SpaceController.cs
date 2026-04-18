using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuickBookApp.Services.Interfaces.ISpaceService;
using QuickBookApp.ViewModel.SpaceVM;

namespace QuickBookApp.Controllers
{
    public class SpaceController : Controller
    {
        private readonly ISpaceService _spaceService;

        public SpaceController(ISpaceService spaceService)
        {
            _spaceService = spaceService;
        }
        public async Task<IActionResult> Index()
        {
            var spaces = await _spaceService.GetAllAsync();
            return View(spaces);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SpaceCreateVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            await _spaceService.CreateAsync(vm);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var space = await _spaceService.GetByIdAsync(id);

            if (space == null)
            {
                Console.WriteLine("null");

                return NotFound();
            }

            return View(space);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var space = await _spaceService.GetByIdForEditAsync(id);

            if (space == null)
                return NotFound();

            var vm = new SpaceEditVM
            {
                Id = space.Id,
                Name = space.Name,
                Location = space.Location,
                PricePerHour = space.PricePerHour,
                Capacity = space.Capacity,
                Type = space.Type
            };

            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, SpaceEditVM vm)
        {
            if (id != vm.Id)
            {
                Console.WriteLine("id");
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                Console.WriteLine("v");
            return View(vm);

            }

            await _spaceService.UpdateAsync(vm);
            TempData["Success"] = "Space updated successfully!";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var space = await _spaceService.GetByIdAsync(id);

            if (space == null)
                return NotFound();

            return View(space);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _spaceService.DeleteAsync(id);
            return RedirectToAction("Index");
        }

    }
}
