using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shravan.API.Models.DTO;
using Shravan.API.Repositories;
using Shravan.API.Services;
using Microsoft.EntityFrameworkCore;

namespace Shravan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly ItokenRepository tokenRepository;
        private readonly IEnumerable<IOtpSender> otpSenders;
        private readonly ILogger<AuthController> logger;

        public AuthController(UserManager<IdentityUser> userManager, ItokenRepository tokenRepository, 
            IEnumerable<IOtpSender> otpSenders, ILogger<AuthController> logger)


        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
            this.otpSenders = otpSenders;
            this.logger = logger;
        }

        // =====================================================
        // 1. REGISTER
        // POST: api/Auth/Register
        // =====================================================

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterRequestDto request)
        {
            var existingEmail = await userManager.FindByEmailAsync(request.Username);

            if (existingEmail != null)
                return BadRequest("An account with this email already exists.");

            var existingPhone = await userManager.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber);

            if (existingPhone)
                return BadRequest("An account with this phone number already exists.");

            var user = new IdentityUser
            {
                UserName = request.Username,
                Email = request.Username,
                PhoneNumber = request.PhoneNumber,
                EmailConfirmed = false,
                PhoneNumberConfirmed = false,
                TwoFactorEnabled = true
            };

            var result = await userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            if (request.Roles != null && request.Roles.Any())
            {
                result = await userManager.AddToRolesAsync(user, request.Roles);

                if (!result.Succeeded)
                {
                    await userManager.DeleteAsync(user);
                    return BadRequest(result.Errors);
                }
            }

            try
            {
                var otp = await userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, "EmailConfirmation");

                var emailSender = GetOtpSender("Email");

                await emailSender.SendOtpAsync(user.Email!, otp, "Email Confirmation");

                return Ok("Registration successful. Please check your email for the verification OTP.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Registration email OTP sending failed.");

                return StatusCode(500, "Account created, but email verification OTP could not be sent.");
            }
        }

        // =====================================================
        // 2. CONFIRM EMAIL
        // POST: api/Auth/ConfirmEmail
        // =====================================================

        [HttpPost("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequestDto request)
        {
            var user = await userManager.FindByEmailAsync(request.Username);

            if (user == null)
                return BadRequest("Invalid email verification request.");

            if (user.EmailConfirmed)
                return BadRequest("Email address is already confirmed.");

            var isValid = await userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultEmailProvider, "EmailConfirmation", request.OtpCode);

            if (!isValid)
                return BadRequest("Invalid or expired email OTP.");

            user.EmailConfirmed = true;

            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            try
            {
                var phoneOtp = await userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultPhoneProvider, "PhoneConfirmation");

                var smsSender = GetOtpSender("Phone");

                await smsSender.SendOtpAsync(user.PhoneNumber!, phoneOtp, "Phone Verification");

                return Ok("Email verified successfully. Please check the application logs for your mobile verification OTP.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Phone verification OTP sending failed.");

                return StatusCode(500, "Email verified, but mobile verification OTP could not be sent. Please request another OTP.");
            }
        }


        [HttpPost("ConfirmPhone")]
        public async Task<IActionResult> ConfirmPhone([FromBody] ConfirmPhoneRequestDto request)
        {
            var user = await userManager.FindByEmailAsync(request.Username);

            if (user == null)
                return BadRequest("Invalid phone verification request.");

            if (!user.EmailConfirmed)
                return BadRequest("Please verify your email first.");

            if (user.PhoneNumberConfirmed)
                return BadRequest("Phone number is already confirmed.");

            var isValid = await userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultPhoneProvider, "PhoneConfirmation", request.OtpCode);

            if (!isValid)
                return BadRequest("Invalid or expired mobile OTP.");

            user.PhoneNumberConfirmed = true;

            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Mobile number verified successfully. Registration is complete. You can now login.");
        }

        // =====================================================
        // 3. LOGIN
        // POST: api/Auth/Login
        // =====================================================

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)

        {
            var user = await userManager.FindByEmailAsync(request.Username);


            // Validate email and password.
            if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))

            {
                return Unauthorized("Username or password incorrect.");

            }

            if (!user.EmailConfirmed || !user.PhoneNumberConfirmed)

                return BadRequest("Please verify both your email address and mobile number before login.");

            var channel = request.OtpChannel.Trim();

            string destination;
            string provider;

            if (channel.Equals("Email", StringComparison.OrdinalIgnoreCase))
            {
                destination = user.Email ?? string.Empty;
                provider = TokenOptions.DefaultEmailProvider;
            }
            else if (channel.Equals("Phone", StringComparison.OrdinalIgnoreCase))
            {
                destination = user.PhoneNumber ?? string.Empty;
                provider = TokenOptions.DefaultPhoneProvider;
            }
            else
            {
                return BadRequest("Invalid OTP channel.");
            }

            if (string.IsNullOrWhiteSpace(destination))
                return BadRequest("No verified destination available.");

            // Generate login OTP using the selected Identity provider.
            var otp = await userManager.GenerateTwoFactorTokenAsync(user, provider);


            try
            {
                var sender = GetOtpSender(channel);

                await sender.SendOtpAsync(destination, otp, "Login");

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Login OTP sending failed.");

                return StatusCode(500, "Unable to send OTP. Please try again.");

            }

            // Do not generate JWT at this stage.
            return Ok(new LoginResponseDto
            {
                RequiresTwoFactor = true,
                Channel = channel,
                DestinationHint = MaskDestination(destination)
            });
        }


        // =====================================================
        // 4. VERIFY LOGIN OTP
        // POST: api/Auth/VerifyOtp
        // =====================================================

        [HttpPost("VerifyOtp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequestDto request)

        {
            var user = await userManager.FindByEmailAsync(request.Username);


            if (user == null)
                return Unauthorized("Invalid verification request.");

            if (!user.EmailConfirmed || !user.PhoneNumberConfirmed)
                return Unauthorized("Both email and mobile number must be verified.");

            string provider;

            if (request.Channel.Equals("Email", StringComparison.OrdinalIgnoreCase))

            {
                provider = TokenOptions.DefaultEmailProvider;

            }
            else if (request.Channel.Equals("Phone", StringComparison.OrdinalIgnoreCase))

            {
                provider = TokenOptions.DefaultPhoneProvider;

            }
            else
            {
                return BadRequest("Invalid OTP channel.");
            }

            // Verify the login OTP.
            var isValid = await userManager.VerifyTwoFactorTokenAsync(user, provider, request.OtpCode);


            if (!isValid)
                return Unauthorized("Invalid or expired OTP.");

            // Retrieve user roles.
            var roles = await userManager.GetRolesAsync(user);

            // Generate JWT only after successful OTP verification.
            var jwtToken = tokenRepository.CreateJWTToken(user, roles.ToList());


            return Ok(new LoginResponseDto
            {
                RequiresTwoFactor = false,
                JwtToken = jwtToken
            });
        }


        // =====================================================
        // 5. FORGOT PASSWORD
        // POST: api/Auth/ForgotPassword
        // =====================================================

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)

        {
            var user = await userManager.FindByEmailAsync(request.Email);


            // Use a generic response to avoid revealing
            // whether an account exists.
            if (user == null || !user.EmailConfirmed)
            {
                return Ok("If the account exists, a password reset OTP will be sent.");

            }

            try
            {
                var otp = await userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, "PasswordReset");

                var sender = GetOtpSender("Email");

                await sender.SendOtpAsync(user.Email!, otp, "Password Reset");




                return Ok("If the account exists, a password reset OTP will be sent.");

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Password reset OTP sending failed.");


                return StatusCode(500, "Unable to process password reset.");

            }
        }


        // =====================================================
        // 6. RESET PASSWORD
        // POST: api/Auth/ResetPassword
        // =====================================================

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)

        {
            var user = await userManager.FindByEmailAsync(request.Email);


            if (user == null)
                return BadRequest("Invalid password reset request.");

            // Validate password reset OTP.
            var isValid = await userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultEmailProvider, "PasswordReset", request.OtpCode);





            if (!isValid)
                return BadRequest("Invalid or expired OTP.");

            // Generate an internal Identity reset token.
            // This token is never exposed to the frontend.
            var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);


            var result = await userManager.ResetPasswordAsync(user, resetToken, request.NewPassword);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Password reset successfully.");
        }


        // =====================================================
        // 7. CHANGE PASSWORD
        // POST: api/Auth/ChangePassword
        // =====================================================

        [Authorize]
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request)

        {
            // Get the currently authenticated user from JWT.
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var result = await userManager.ChangePasswordAsync(user, request.OldPassword, request.NewPassword);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Password changed successfully.");
        }


        // =====================================================
        // HELPER METHODS
        // =====================================================

        // Select the appropriate OTP sender.
        private IOtpSender GetOtpSender(string channel)
        {
            var sender = otpSenders.FirstOrDefault(x =>
                x.Channel.Equals(channel, StringComparison.OrdinalIgnoreCase));


            if (sender == null)
                throw new InvalidOperationException($"OTP sender for {channel} is not configured.");


            return sender;
        }


        // Mask email or phone number in API responses.
        private static string MaskDestination(string destination)
        {
            if (destination.Contains('@'))
            {
                var parts = destination.Split('@');

                var visible = parts[0].Length > 2
                    ? parts[0][..2]
                    : parts[0];

                return $"{visible}***@{parts[1]}";
            }

            if (destination.Length <= 4)
                return "****";

            return new string('*', destination.Length - 4) + destination[^4..];

        }
    }
}