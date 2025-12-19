using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace AutoLAND.Models
{
    public class CarAd
    {
        public int Id { get; set; }                 // PK

        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }

        public int Year { get; set; }
        public int Mileage { get; set; }
        public int Power { get; set; }
        public int CubicCapacity { get; set; }
        public string Color { get; set; } = null!;

        public ICollection<CarImage> Images { get; set; } = new List<CarImage>();

        // ======================
        // FK ID-evi (binduju se)
        // ======================
        public int BodyTypeId { get; set; }
        public int FuelTypeId { get; set; }
        public int TransmissionTypeId { get; set; }
        public int ModelId { get; set; }

        // ======================
        // NAVIGACIONI ENTITETI
        // NE BINDUJU SE IZ FORME
        // ======================
        [BindNever]
        public BodyType BodyType { get; set; } = null!;

        [BindNever]
        public FuelType FuelType { get; set; } = null!;

        [BindNever]
        public TransmissionType TransmissionType { get; set; } = null!;

        [BindNever]
        public CarModel Model { get; set; } = null!;

        // ======================
        // KORISNIK
        // ======================
        public string OwnerId { get; set; } = null!;

        [BindNever]
        public ApplicationUser Owner { get; set; } = null!;

        public int ViewsCount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
