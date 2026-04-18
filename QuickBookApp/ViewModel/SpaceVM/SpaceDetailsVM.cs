using QuickBookApp.Models;

namespace QuickBookApp.ViewModel.SpaceVM
{
    public class SpaceDetailsVM
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Location { get; set; }

        public decimal PricePerHour { get; set; }
        public int Capacity { get; set; }
        public SpaceType Type { get; set; }

        public List<string> BookingsCustomers { get; set; }
        public List<string> Images { get; set; } = new();
    }
}
