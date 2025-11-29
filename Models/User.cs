namespace AuthAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public int FailedAttempts { get; set; }
        public bool IsLocked { get; set; }
        public string? Phone { get; set; }

        public string? OTP { get; set; }
        public DateTime? OTPExpireTime { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool IsActive { get; set; }

        public string? ResetKey { get; set; }
        public string? OtpCode { get; set; }
        public DateTime? OtpExpiry { get; set; }

        public string? FullName { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsBlocked { get; set; }
        public string Role { get; set; } = "User";
        public bool IsEmailVerified { get; set; }
        public DateTime? LastLogin { get; set; }
        public int FailedLoginCount { get; set; }
        public DateTime? LockoutEnd { get; set; }


        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        public string? Mobile { get; set; }
        public string? CountryCode { get; set; }
    }
}
