using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeHub.Application.Services;
using RecipeHub.Domain.DTOs;
using RecipeHub.Domain.Entities;
using RecipeHub.Infrastructure.Data;

namespace RecipeHub.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly RecipeHubDBContext _context;
        private readonly IConfiguration _configuration;
        private readonly EmailService _emailService;
        private readonly OtpService _otpService;

        public AuthController(RecipeHubDBContext context, IConfiguration configuration, EmailService emailService, OtpService otpService)
        {
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
            _otpService = otpService;
        }
        [HttpPost("signup")]
        public async Task<ActionResult> SignUp(UserRegistrationDto userDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var isUserExist = await _context.Users.AnyAsync(em => em.Email == userDto.Email);
            if (isUserExist)
            {
                return BadRequest("This Email is already registered in the system.");
            }
            var user = new User
            {
                Email = userDto.Email,
                Name = userDto.Name,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.Password)
                //isVerified = false
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Generate OTP
            var otp = await _otpService.GenerateOtpAsync(user.Email);
            await _emailService.SendEmailAsync(user.Email, "Verify your account", $"Your OTP is {otp}");

            return Ok(new { Message = "Signup successful. Please verify your email.", UserId = user.UserId });
        }

        [HttpPost("verify-otp")]
        public async Task<ActionResult> VerifyOtp(string email, string otp)
        {
            var result = await _otpService.VerifyOtpAsync(email, otp);
            if (!result)
                return BadRequest("Invalid or expired OTP");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return NotFound("User not found");

            //user.IsVerified = true;
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Email verified successfully" });
        }
    }
}
