using Simple_Proj.Context;
using Simple_Proj.DTOs;
using Simple_Proj.Entities;
using Simple_Proj.Interface.Repository;
using Simple_Proj.Interface.Service;

namespace Simple_Proj.Implementation.Services
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _repo;
        public CarService(ICarRepository repo) => _repo = repo;


        public async Task<IEnumerable<Car>> GetAllCarsAsync() => await _repo.GetAllAsync();

        public async Task<Car?> GetCarByIdAsync(Guid id) => await _repo.GetByIdAsync(id);

        public async Task<CarDTO> CreateCarAsync(CreateRequestModel dto)
        {
            var car = new Car
            {
                Brand = dto.Brand,
                Model = dto.Model,
                PlateNumber = dto.PlateNumber,
                Id = dto.Id,
               
            };

            await _repo.AddAsync(car);
            return MapToDTO(car);
        }



        public async Task<bool> DeleteCarAsync(Guid id)
        {
            var car = await _repo.GetByIdAsync(id);
            if (car == null) return false;

            await _repo.DeleteAsync(car);
            await _repo.SaveChangesAsync();
            return true;
        }

        public async Task<CarDTO> UpdateAsync(Guid id, UpdateRequestModel dto)
        {
            var updated = new Car
            {
                Id = id, 
                Model = dto.Model,
                Brand = dto.Brand,
                PlateNumber = dto.PlateNumber,
                LastUpdated = DateTime.UtcNow

            };

            var result = await _repo.UpdateAsync(id, updated);

            return result == null ? null : MapToDTO(result);

        }

        private CarDTO MapToDTO(Car result)
        {
            return new CarDTO
            {

                Id = result.Id,
                Model = result.Model,
                Brand = result.Brand,
                PlateNumber = result.PlateNumber,
                LastUpdated = DateTime.UtcNow

            };
        }
    }
}
