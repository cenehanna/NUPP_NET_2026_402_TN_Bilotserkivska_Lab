using Zoo.Infrastructure.Models;

namespace Zoo.MVC.Models
{
    public class AnimalViewModel
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Species { get; set; }
        public int Age { get; set; }
        public Guid? EnclosureId { get; set; }
        public EnclosureModel? Enclosure { get; set; }
        public List<EnclosureModel> AvailableEnclosures { get; set; } = new();
    }
}
