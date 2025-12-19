using AutoLAND.Models;

namespace AutoLAND.Services
{
    public interface ICarAdService
    {
        Task<IEnumerable<CarAd>> GetAllAsync();
        Task<CarAd?> GetByIdAsync(int id);
        Task CreateAsync(CarAd carAd);
        Task UpdateAsync(CarAd carAd);
        Task DeleteAsync(int id);

        // 👇 OVO JE BITNO ZA DROPDOWNE
        Task<(
            IEnumerable<FuelType> FuelTypes,
            IEnumerable<BodyType> BodyTypes,
            IEnumerable<TransmissionType> TransmissionTypes,
            IEnumerable<CarModel> Models
        )> GetLookupsAsync();
    }
}
