using Simple_Proj.DTOs;
using Simple_Proj.Entities;

namespace Simple_Proj.Interface.Repository
{
    public interface ICarRepository
    {
       
            Task<IEnumerable<Car>> GetAllAsync();
            Task<Car?> GetByIdAsync(Guid id);
            Task<Car> AddAsync(Car car);
            Task<Car> UpdateAsync(Guid id, Car updated);
            Task DeleteAsync(Car car);
            Task SaveChangesAsync();
    }

}
