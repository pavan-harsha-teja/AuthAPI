using AuthAPI.Data;
using AuthAPI.DTOs;
using AuthAPI.Helpers;
using AuthAPI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;

namespace AuthAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly JwtHelper _jwt;
        private readonly PasswordHasher _hasher;
        private readonly IEmailService _emailService;
        private readonly OtpStore _otpStore;

        public AuthService(AppDbContext db, JwtHelper jwt, PasswordHasher hasher, IEmailService emailService, OtpStore otpStore)
        {
            _db = db;
            _jwt = jwt;
            _hasher = hasher;
            _emailService = emailService;
            _otpStore = otpStore;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == request.Email);

            if (user == null || !_hasher.Verify(request.Password, user.PasswordHash))
            {
                return new LoginResponse
                {
                    Token = string.Empty,
                    Email = string.Empty
                };
            }

            var token = _jwt.GenerateToken(user);

            return new LoginResponse
            {
                Token = token,
                Email = user.Email
            };
        }

        public async Task<bool> CheckEmailAsync(string email)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email);
            return user != null;
        }

        public async Task SendOtpAsync(ForgetPasswordRequest request)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == request.Email);
            if (user == null) return;

            var otp = new Random().Next(100000, 999999).ToString();

            _otpStore.SaveOtp(request.Email, otp);

            await _emailService.SendEmailAsync(request.Email, "Your OTP Code", $"Your OTP is: {otp}");
        }

        public Task<bool> ValidateOtpAsync(OTPValidationRequest request)
        {
            var isValid = _otpStore.ValidateOtp(request.Email, request.OTP);
            return Task.FromResult(isValid);
        }

        public async Task ResetPasswordAsync(ResetPasswordRequest request)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == request.Email);
            if (user == null) return;

            user.PasswordHash = _hasher.Hash(request.NewPassword);
            await _db.SaveChangesAsync();
        }

        public async Task<string> RefreshTokenAsync(RefreshRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.RefreshToken))
                return string.Empty;

            var handler = new JwtSecurityTokenHandler();

            JwtSecurityToken jwt;
            try
            {
                jwt = handler.ReadJwtToken(request.RefreshToken);
            }
            catch
            {
                return string.Empty;
            }

            var email = jwt.Payload["email"]?.ToString();
            if (string.IsNullOrEmpty(email))
                return string.Empty;

            var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email);
            if (user == null) return string.Empty;

            return _jwt.GenerateToken(user);
        }

        public async Task ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return;

            if (!_hasher.Verify(oldPassword, user.PasswordHash)) return;

            user.PasswordHash = _hasher.Hash(newPassword);
            await _db.SaveChangesAsync();
        }
    }
}
