using QuickBookApp.Services.Interfaces.IImageService;

namespace QuickBookApp.Services.Implementations.ImageService
{
    public class ImageService : IImageService
    {
        public string SaveImage(IFormFile image)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);

            var path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/images",
                fileName
            );

            using (var stream = new FileStream(path, FileMode.Create))
            {
                image.CopyTo(stream);
            }

            return "/images/" + fileName;
        }
    }
}
