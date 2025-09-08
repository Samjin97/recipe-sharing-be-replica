using RecipeHub.Application.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeHub.Application.Services
{
    public class OtpService
    {
        private readonly IStore _otpStore;

        public OtpService(IStore otpStore)
        {
            _otpStore = otpStore;
        }

        public async Task<string> GenerateOtpAsync(string email)
        {
            var otp = new Random().Next(100000, 999999).ToString();
            await _otpStore.SetAsync(email, otp, TimeSpan.FromMinutes(5));
            return otp;
        }

        public async Task<bool> VerifyOtpAsync(string email, string otp)
        {
            var storedOtp = await _otpStore.GetAsync(email);
            if (storedOtp == otp)
            {
                await _otpStore.DeleteAsync(email);
                return true;
            }
            return false;
        }
    }

}
