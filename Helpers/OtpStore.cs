using System;
using System.Collections.Concurrent;

namespace AuthAPI.Helpers
{
    public class OtpStore
    {
        private readonly ConcurrentDictionary<string, string> _otpMemory = new();

        public void SaveOtp(string email, string otp)
        {
            _otpMemory[email] = otp;
        }

        public bool ValidateOtp(string email, string otp)
        {
            if (_otpMemory.TryGetValue(email, out var storedOtp))
            {
                return storedOtp == otp;
            }
            return false;
        }
    }
}
