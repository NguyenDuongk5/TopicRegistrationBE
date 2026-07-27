using System.Threading.Tasks;
using TopicRegistrationService.DTOs.Auth;
using TopicRegistrationService.DTOs.User;

namespace TopicRegistrationService.IService
{
    public interface IUserService
    {
        Task<UserResponseDTO> AuthenticateAsync(LoginDTO loginDto);
        Task<string> LogoutAsync();
        Task<string> ForgotPasswordAsync(string email);
        Task<string> ResetPasswordAsync(ResetPasswordDTO dto);
        Task<string> ChangePasswordAsync(ChangePasswordDTO dto);
        
        Task<UserProfileDTO> GetProfile(int id);
        Task<string> UpdateProfile(int id, UserProfileDTO dto);
        Task<string> LockAccount(int id);
        Task<string> UnlockAccount(int id);
    }
}
