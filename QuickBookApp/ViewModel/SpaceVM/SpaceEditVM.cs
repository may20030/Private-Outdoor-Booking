using QuickBookApp.Models;
using System.ComponentModel.DataAnnotations;

namespace QuickBookApp.ViewModel.SpaceVM
{
    public class SpaceEditVM
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Location { get; set; }

        [Range(0, 10000)]
        public decimal PricePerHour { get; set; }

        [Range(1, 1000)]
        public int Capacity { get; set; }

        [Required]
        public SpaceType Type { get; set; }
        //public List<IFormFile> NewImages { get; set; }
        //public List<ExistingImageVM> ExistingImages { get; set; }
    }
}
