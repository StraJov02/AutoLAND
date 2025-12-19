using System.ComponentModel.DataAnnotations.Schema;

namespace AutoLAND.Models
{
    public class CarImage
    {
        public int Id { get; set; }

        public string ImagePath { get; set; } = null!;

        // FK ka oglasu
        public int CarAdId { get; set; }
        public CarAd CarAd { get; set; } = null!;
    }
}
