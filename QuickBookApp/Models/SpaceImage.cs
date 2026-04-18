namespace QuickBookApp.Models
{
    public class SpaceImage : BaseEntity
    {
        public string ImageUrl { get; set; }

        public int SpaceId { get; set; }
        public Space Space { get; set; }
    }
}
