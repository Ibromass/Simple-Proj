using Microsoft.EntityFrameworkCore;
using Simple_Proj.Context;
using Simple_Proj.Entities;
using Simple_Proj.Interface.Repository;

namespace Simple_Proj.Implementation.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly CTDbContext _context;

        public UserRepository(CTDbContext context)
        {
            _context = context;
        }

        // Returns all users and includes their list of cars
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.Include(u => u.Cars).ToListAsync();
        }

        // Finds a specific user by their Guid
        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users
                .Include(u => u.Cars)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        // Adds a new user to the context
        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        // Saves all changes made in the context to the database
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
