using Microsoft.AspNetCore.Razor.TagHelpers;
using QuickBookApp.BookingDbContext;
using QuickBookApp.Models;
using QuickBookApp.Services.Interfaces.IImageService;
using QuickBookApp.Services.Interfaces.ISpaceService;
using QuickBookApp.ViewModel.SpaceVM;
using Microsoft.EntityFrameworkCore;

namespace QuickBookApp.Services.Implementations.SpaceService
{
    public class SpaceService : ISpaceService
    {
        private readonly AppDbContext _context;
        private readonly IImageService _imageService;

        public SpaceService(AppDbContext context, IImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }
        public async Task<List<SpaceListVM>> GetAllAsync()
        {
            return await _context.Spaces
                .Select(s => new SpaceListVM
                {
                    Id = s.Id,
                    Name = s.Name,
                    Location = s.Location,
                    PricePerHour = s.PricePerHour,
                    Capacity = s.Capacity,
                    Type = s.Type,
                    Images = s.Images.Select(i => i.ImageUrl).ToList()
                })
                .ToListAsync();
        }
        public async Task CreateAsync(SpaceCreateVM vm)
        {
            var space = new Space
            {
                Name = vm.Name,
                Location = vm.Location,
                PricePerHour = vm.PricePerHour,
                Capacity = vm.Capacity,
                Type = vm.Type
            };

            _context.Spaces.Add(space);
            await _context.SaveChangesAsync();

            if (vm.Images != null && vm.Images.Count > 0)
            {
                foreach (var img in vm.Images)
                {
                    var path = _imageService.SaveImage(img);

                    _context.SpaceImages.Add(new SpaceImage
                    {
                        SpaceId = space.Id,
                        ImageUrl = path
                    });
                }

                await _context.SaveChangesAsync();
            }
        }
        public async Task UpdateAsync(SpaceEditVM vm)
        {
            var space = await _context.Spaces
                .Include(s => s.Images)
                .FirstOrDefaultAsync(s => s.Id == vm.Id);

            if (space == null)
                return;

            space.Name = vm.Name;
            space.Location = vm.Location;
            space.PricePerHour = vm.PricePerHour;
            space.Capacity = vm.Capacity;
            space.Type = vm.Type;

          

            await _context.SaveChangesAsync();
        }
        public async Task<SpaceDetailsVM?> GetByIdAsync(int id)
        {
            return await _context.Spaces
                .Include(x => x.Images)
                .Include(x => x.Bookings)
                .Where(x => x.Id == id && !x.IsDeleted)
                .Select(x => new SpaceDetailsVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Location = x.Location,
                    PricePerHour = x.PricePerHour,
                    Capacity = x.Capacity,
                    Type = x.Type,

                    Images = x.Images
                        .Select(img => img.ImageUrl)
                        .ToList(),

                    BookingsCustomers = x.Bookings
                        .Where(b => !b.IsDeleted)
                        .Select(b => b.CustomerName)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }
        public async Task<SpaceEditVM> GetByIdForEditAsync(int id)
        {
            var space = await _context.Spaces.FirstOrDefaultAsync(s => s.Id == id);

            if (space == null)
                return null;

            return new SpaceEditVM
            {
                Id = space.Id,
                Name = space.Name,
                Location = space.Location,
                PricePerHour = space.PricePerHour,
                Capacity = space.Capacity,
                Type = space.Type
            };
        }
        public async Task DeleteAsync(int id)
        {
            var space = await _context.Spaces
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (space == null)
                return;

            space.IsDeleted = true;
            space.UpdatedAt = DateTime.Now;

            _context.Spaces.Update(space);
            await _context.SaveChangesAsync();
        }

    }
}
