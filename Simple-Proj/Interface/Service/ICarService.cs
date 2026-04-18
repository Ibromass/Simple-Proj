using Simple_Proj.Entities;
using Simple_Proj.DTOs;
namespace Simple_Proj.Interface.Service
{
    public interface ICarService
    {
        Task<Car?> GetCarByIdAsync(Guid id);
        Task<IEnumerable<Car>> GetAllCarsAsync();
        Task<CarDTO> CreateCarAsync(CreateRequestModel dto);
        Task<CarDTO> UpdateAsync(Guid id, UpdateRequestModel dto);
        Task<bool> DeleteCarAsync(Guid id);
    }
}
