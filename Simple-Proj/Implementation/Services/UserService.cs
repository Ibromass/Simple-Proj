using Simple_Proj.Entities;
using Simple_Proj.Interface.Repository;
using Simple_Proj.Interface.Service;

namespace Simple_Proj.Implementation.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo) => _repo = repo;

        public async Task<User> RegisterUserAsync(User user)
        {
            user.Id = Guid.NewGuid(); // Create the unique ID here
            await _repo.AddAsync(user);
            await _repo.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetUserAsync(Guid id) => await _repo.GetByIdAsync(id);
    }
}
