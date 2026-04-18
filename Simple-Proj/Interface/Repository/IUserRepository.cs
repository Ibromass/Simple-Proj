using Simple_Proj.Entities;

namespace Simple_Proj.Interface.Repository
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();

        // Get a specific user and their cars by ID
        Task<User?> GetByIdAsync(Guid id);

        // Prepare a new user to be saved
        Task AddAsync(User user);

        // Push all changes (Add/Update/Delete) to the database
        Task SaveChangesAsync();
    }
}
