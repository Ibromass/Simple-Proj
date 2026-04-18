using Simple_Proj.Entities;

namespace Simple_Proj.Interface.Service
{
    public interface IUserService
    {
        Task<User> RegisterUserAsync(User user);
        Task<User?> GetUserAsync(Guid id);
    }
}
