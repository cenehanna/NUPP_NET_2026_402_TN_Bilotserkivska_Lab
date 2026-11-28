using Zoo.Infrastructure.Models;

namespace Zoo.MVC.Models
{
    public class EnclosureViewModel
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public double Area { get; set; }
        public int Capacity { get; set; }
        public List<AnimalModel> Animals { get; set; } = new();
    }
}
