namespace AuthAPI.DTOs
{
    public class OTPValidationRequest
    {
        public string Email { get; set; } = string.Empty;
        public string OTP { get; set; } = string.Empty;
    }
}
