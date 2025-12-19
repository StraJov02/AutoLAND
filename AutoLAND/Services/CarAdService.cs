using AutoLAND.Models;
using AutoLAND.Repositories;
using AutoLAND.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoLAND.Services
{
    public class CarAdService : ICarAdService
    {
        private readonly IRepository<CarAd> _repository;
        private readonly ApplicationDbContext _context;

        public CarAdService(
            IRepository<CarAd> repository,
            ApplicationDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<IEnumerable<CarAd>> GetAllAsync()
            => await _repository.GetAllAsync();

        public async Task<CarAd?> GetByIdAsync(int id)
            => await _repository.GetByIdAsync(id);

        public async Task CreateAsync(CarAd carAd)
        {
            await _repository.AddAsync(carAd);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(CarAd carAd)
        {
            _repository.Update(carAd);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var ad = await _repository.GetByIdAsync(id);
            if (ad != null)
            {
                _repository.Delete(ad);
                await _repository.SaveChangesAsync();
            }
        }

        // 👇 DROPDOWN PODACI
        public async Task<(
            IEnumerable<FuelType>,
            IEnumerable<BodyType>,
            IEnumerable<TransmissionType>,
            IEnumerable<CarModel>
        )> GetLookupsAsync()
        {
            return (
                await _context.FuelTypes.ToListAsync(),
                await _context.BodyTypes.ToListAsync(),
                await _context.TransmissionTypes.ToListAsync(),
                await _context.CarModels.ToListAsync()
            );
        }
    }
}
