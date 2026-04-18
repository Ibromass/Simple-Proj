using Simple_Proj.Context;
using Simple_Proj.Entities;
using Microsoft.EntityFrameworkCore;

using Simple_Proj.Interface.Repository;
using Simple_Proj.DTOs;

namespace Simple_Proj.Implementation.Repository
{
    public class CarRepository : ICarRepository
    {
        private readonly CTDbContext _context;

        public CarRepository(CTDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Car>> GetAllAsync()
        {
            return await _context.Cars
                .ToListAsync();
        }
        public async Task<Car> GetByIdAsync(Guid id)
        {
            return await _context.Cars
            .FirstOrDefaultAsync(c => c.Id == id);
        }
       
        public async Task AddAsync(Car car)
        {
            await _context.Cars.AddAsync(car);
        }

        public async Task<Car> UpdateAsync(Guid id, Car updated)
        {
            var existing = await _context.Cars.FindAsync(id);
            if (existing == null) return null;

            existing.Model = updated.Model;
            existing.PlateNumber = updated.PlateNumber;
            existing.Brand = updated.Brand;
            existing.LastUpdated = updated.LastUpdated;
            await _context.SaveChangesAsync();
            return existing;
        }
        public async Task DeleteAsync(Car car)
        {
            _context.Cars.Remove(car);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
