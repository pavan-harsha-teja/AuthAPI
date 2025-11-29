using AuthAPI.DTOs;
using AuthAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _auth.LoginAsync(request);
            return Ok(result);
        }

        [HttpGet("check-email")]
        public async Task<IActionResult> CheckEmail([FromQuery] string email)
        {
            var exists = await _auth.CheckEmailAsync(email);
            return Ok(new CheckEmailResponse { Exists = exists });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> SendOtp([FromBody] ForgetPasswordRequest request)
        {
            await _auth.SendOtpAsync(request);
            return Ok(new { Message = "OTP sent" });
        }

        [HttpPost("forgot-password/validate")]
        public async Task<IActionResult> ValidateOtp([FromBody] OTPValidationRequest request)
        {
            var valid = await _auth.ValidateOtpAsync(request);
            return Ok(new { Valid = valid });
        }

        [HttpPost("forgot-password/reset")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            await _auth.ResetPasswordAsync(request);
            return Ok(new { Message = "Password updated" });
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
        {
            var newToken = await _auth.RefreshTokenAsync(request);
            return Ok(new { Token = newToken });
        }
    }
}
