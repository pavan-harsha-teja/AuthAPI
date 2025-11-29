using AuthAPI.DTOs;
using System.Threading.Tasks;

namespace AuthAPI.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task SendOtpAsync(ForgetPasswordRequest request);
        Task<bool> ValidateOtpAsync(OTPValidationRequest request);
        Task ResetPasswordAsync(ResetPasswordRequest request);
        Task<string> RefreshTokenAsync(RefreshRequest request);
        Task ChangePasswordAsync(int userId, string oldPassword, string newPassword);
        Task<bool> CheckEmailAsync(string email);
    }
}
