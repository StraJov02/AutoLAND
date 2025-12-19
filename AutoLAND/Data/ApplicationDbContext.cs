using AutoLAND.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AutoLAND.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CarAd> CarAds { get; set; } = null!;
        public DbSet<CarMake> CarMakes { get; set; } = null!;
        public DbSet<CarModel> CarModels { get; set; } = null!;
        public DbSet<FuelType> FuelTypes { get; set; } = null!;
        public DbSet<BodyType> BodyTypes { get; set; } = null!;
        public DbSet<TransmissionType> TransmissionTypes { get; set; } = null!;
        public DbSet<CarImage> CarImages { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // --------------------
            // FUEL TYPES
            // --------------------
            builder.Entity<FuelType>().HasData(
                new FuelType { Id = 1, Name = "Benzin" },
                new FuelType { Id = 2, Name = "Dizel" },
                new FuelType { Id = 3, Name = "Hibrid" },
                new FuelType { Id = 4, Name = "Električni" }
            );

            // --------------------
            // TRANSMISSION TYPES
            // --------------------
            builder.Entity<TransmissionType>().HasData(
                new TransmissionType { Id = 1, Name = "Manuelni" },
                new TransmissionType { Id = 2, Name = "Automatski" }
            );

            // --------------------
            // BODY TYPES
            // --------------------
            builder.Entity<BodyType>().HasData(
                new BodyType { Id = 1, Name = "Limuzina" },
                new BodyType { Id = 2, Name = "Hečbek" },
                new BodyType { Id = 3, Name = "Karavan" },
                new BodyType { Id = 4, Name = "SUV" },
                new BodyType { Id = 5, Name = "Kupe" }
            );

            // --------------------
            // CAR MAKES
            // --------------------
            builder.Entity<CarMake>().HasData(
                new CarMake { Id = 1, Name = "BMW" },
                new CarMake { Id = 2, Name = "Audi" },
                new CarMake { Id = 3, Name = "Mercedes" }
            );

            // --------------------
            // CAR MODELS (vezani za marku)
            // --------------------
            builder.Entity<CarModel>().HasData(
                new CarModel { Id = 1, Name = "Serija 3", CarMakeId = 1 },
                new CarModel { Id = 2, Name = "Serija 5", CarMakeId = 1 },
                new CarModel { Id = 3, Name = "A4", CarMakeId = 2 },
                new CarModel { Id = 4, Name = "A6", CarMakeId = 2 },
                new CarModel { Id = 5, Name = "C Klasa", CarMakeId = 3 },
                new CarModel { Id = 6, Name = "E Klasa", CarMakeId = 3 }
            );
        }
    }
}
