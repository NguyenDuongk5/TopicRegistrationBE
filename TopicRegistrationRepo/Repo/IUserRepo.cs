using System.Threading.Tasks;
using TopicRegistrationRepo.Entity;

namespace TopicRegistrationRepo.Repo
{
    public interface IUserRepo
    {
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetByEmailAsync(string email);
        Task<User> GetByIdAsync(int userId);
        Task UpdateAsync(User user);
        Task ChangePasswordAsync(int userId, string password);
        Task<User> GetByUsernameOrEmailAsync(string account);
    }
}
