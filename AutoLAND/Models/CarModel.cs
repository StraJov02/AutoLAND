namespace AutoLAND.Models
{
    public class CarModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        // FK ka CarMake
        public int CarMakeId { get; set; }
        public CarMake Make { get; set; } = null!;
    }
}
