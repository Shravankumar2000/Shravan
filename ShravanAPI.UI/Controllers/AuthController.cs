using Microsoft.AspNetCore.Mvc;
using ShravanAPI.UI.Models;
using ShravanAPI.UI.Models.DTO;
using System.Text;
using System.Text.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ShravanAPI.UI.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        private const string PendingEmailKey = "PendingEmail";
        private const string PendingChannelKey = "PendingChannel";
        private const string PendingResetEmailKey = "PendingResetEmail";
        private const string PendingPhoneEmailKey = "PendingPhoneEmail";

        // =====================================================
        // LOGIN
        // =====================================================

        [HttpGet]

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (string.IsNullOrWhiteSpace(model.OtpChannel) || (!model.OtpChannel.Equals("Email", StringComparison.OrdinalIgnoreCase) && !model.OtpChannel.Equals("Phone", StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(nameof(model.OtpChannel), "Please select a valid OTP channel.");
                return View(model);
            }

            var client = httpClientFactory.CreateClient("NZWalksApi");

            var response = await client.PostAsJsonAsync("api/Auth/Login", model);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await response.Content.ReadAsStringAsync();
                return View(model);
            }

            var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            if (loginResponse == null || !loginResponse.RequiresTwoFactor)
            {
                ViewBag.Error = "Unable to initiate OTP verification.";
                return View(model);
            }

            // Store pending authentication details in server-side session.
            HttpContext.Session.SetString(PendingEmailKey, model.Username);
            HttpContext.Session.SetString(PendingChannelKey, model.OtpChannel);

            TempData["Success"] = $"OTP sent to {loginResponse.DestinationHint}.";

            return RedirectToAction(nameof(VerifyOtp));
        }

        // =====================================================
        // VERIFY LOGIN OTP
        // =====================================================

        [HttpGet]
        public IActionResult VerifyOtp()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString(PendingEmailKey)))
                return RedirectToAction(nameof(Login));

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> VerifyOtp(OtpViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = HttpContext.Session.GetString(PendingEmailKey);
            var channel = HttpContext.Session.GetString(PendingChannelKey);

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(channel))
                return RedirectToAction(nameof(Login));

            var client = httpClientFactory.CreateClient("NZWalksApi");

            // Account details come from server-side session, not browser input.
            var requestData = new VerifyOtpRequestDto
            {
                Username = email,
                Channel = channel,
                OtpCode = model.OtpCode
            };

            var response = await client.PostAsJsonAsync("api/Auth/VerifyOtp", requestData);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await response.Content.ReadAsStringAsync();
                return View(model);
            }

            var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

            if (loginResponse == null || string.IsNullOrEmpty(loginResponse.JwtToken))
            {
                ViewBag.Error = "Unable to complete login.";
                return View(model);
            }

            // Store JWT after successful OTP verification.
            HttpContext.Session.SetString("JWToken", loginResponse.JwtToken);
            HttpContext.Session.SetString("UserEmail", email);

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(loginResponse.JwtToken);
            var roles = jwtToken.Claims.Where(c => c.Type == ClaimTypes.Role || c.Type == "role").Select(c => c.Value).ToList();

            HttpContext.Session.SetString("UserRoles", string.Join(",", roles));

            // Clear pending authentication details.
            HttpContext.Session.Remove(PendingEmailKey);
            HttpContext.Session.Remove(PendingChannelKey);

            return RedirectToAction("Index", "Regions");
        }

        // =====================================================
        // REGISTER
        // =====================================================

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid || model.Roles == null || !model.Roles.Any())
            {
                ViewBag.Error = "Please enter valid details and select at least one role.";
                return View(model);
            }

            var client = httpClientFactory.CreateClient("NZWalksApi");

            var response = await client.PostAsJsonAsync("api/Auth/Register", model);

            if (response.IsSuccessStatusCode)
            {
                HttpContext.Session.SetString(PendingEmailKey, model.Username);

                TempData["Success"] = "Registration successful. Please verify your email.";

                return RedirectToAction(nameof(ConfirmEmail));
            }

            ViewBag.Error = await response.Content.ReadAsStringAsync();
            return View(model);
        }

        // =====================================================
        // CONFIRM EMAIL
        // =====================================================

        [HttpGet]
        public IActionResult ConfirmEmail()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString(PendingEmailKey)))
                return RedirectToAction(nameof(Register));

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> ConfirmEmail(OtpViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = HttpContext.Session.GetString(PendingEmailKey);

            if (string.IsNullOrEmpty(email))
                return RedirectToAction(nameof(Register));

            var client = httpClientFactory.CreateClient("NZWalksApi");

            var requestData = new ConfirmEmailRequestDto { Username = email, OtpCode = model.OtpCode };

            var response = await client.PostAsJsonAsync("api/Auth/ConfirmEmail", requestData);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await response.Content.ReadAsStringAsync();
                return View(model);
            }

            // Move the pending account into the phone verification stage.
            HttpContext.Session.Remove(PendingEmailKey);
            HttpContext.Session.SetString(PendingPhoneEmailKey, email);

            TempData["Success"] = "Email verified! Now verify your mobile number.";

            return RedirectToAction(nameof(ConfirmPhone));
        }

        [HttpGet]
        public IActionResult ConfirmPhone()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString(PendingPhoneEmailKey)))
                return RedirectToAction(nameof(Register));

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> ConfirmPhone(OtpViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = HttpContext.Session.GetString(PendingPhoneEmailKey);

            if (string.IsNullOrEmpty(email))
                return RedirectToAction(nameof(Register));

            var client = httpClientFactory.CreateClient("NZWalksApi");

            var requestData = new ConfirmPhoneRequestDto { Username = email, OtpCode = model.OtpCode };

            var response = await client.PostAsJsonAsync("api/Auth/ConfirmPhone", requestData);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await response.Content.ReadAsStringAsync();
                return View(model);
            }

            HttpContext.Session.Remove(PendingPhoneEmailKey);

            TempData["Success"] = "Email and mobile number verified successfully. Your registration is complete.";

            return RedirectToAction(nameof(Login));
        }

        // =====================================================
        // FORGOT PASSWORD
        // =====================================================

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = httpClientFactory.CreateClient("NZWalksApi");

            var response = await client.PostAsJsonAsync("api/Auth/ForgotPassword", model);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Unable to process your request. Please try again.";
                return View(model);
            }

            HttpContext.Session.SetString(PendingResetEmailKey, model.Email);

            return RedirectToAction(nameof(ResetPassword));
        }

        // =====================================================
        // RESET PASSWORD
        // =====================================================

        [HttpGet]
        public IActionResult ResetPassword()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString(PendingResetEmailKey)))
                return RedirectToAction(nameof(ForgotPassword));

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = HttpContext.Session.GetString(PendingResetEmailKey);

            if (string.IsNullOrEmpty(email))
                return RedirectToAction(nameof(ForgotPassword));

            var client = httpClientFactory.CreateClient("NZWalksApi");

            var requestData = new ResetPasswordRequestDto
            {
                Email = email,
                OtpCode = model.OtpCode,
                NewPassword = model.NewPassword
            };

            var response = await client.PostAsJsonAsync("api/Auth/ResetPassword", requestData);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await response.Content.ReadAsStringAsync();
                return View(model);
            }

            HttpContext.Session.Remove(PendingResetEmailKey);

            TempData["Success"] = "Password reset successfully. Please login.";

            return RedirectToAction(nameof(Login));
        }

        // =====================================================
        // CHANGE PASSWORD
        // =====================================================

        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("JWToken")))
                return RedirectToAction(nameof(Login));

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = httpClientFactory.CreateClient("NZWalksApi");

            var requestData = new ChangePasswordRequestDto
            {
                OldPassword = model.OldPassword,
                NewPassword = model.NewPassword
            };

            var response = await client.PostAsJsonAsync("api/Auth/ChangePassword", requestData);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await response.Content.ReadAsStringAsync();
                return View(model);
            }

            TempData["Success"] = "Password changed successfully.";

            return RedirectToAction("Index", "Regions");
        }

        // =====================================================
        // LOGOUT
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            // Explicitly delete the session cookie from the browser.
            Response.Cookies.Delete(".AspNetCore.Session", new CookieOptions
            {
                Path = "/",
                Secure = true,
                SameSite = SameSiteMode.Lax
            });

            return RedirectToAction("Login", "Auth");
        }



        // =====================================================
        // RESEND OTP
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendLoginOtp()
        {
            var email = HttpContext.Session.GetString(PendingEmailKey);
            var channel = HttpContext.Session.GetString(PendingChannelKey);

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(channel))
                return RedirectToAction(nameof(Login));

            var client = httpClientFactory.CreateClient("NZWalksApi");
            var response = await client.PostAsJsonAsync("api/Auth/ResendLoginOtp", new { Username = email, Channel = channel });

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await response.Content.ReadAsStringAsync();
                return View("VerifyOtp");
            }

            TempData["Success"] = "A new OTP has been sent.";
            return RedirectToAction(nameof(VerifyOtp));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendRegistrationEmailOtp()
        {
            var email = HttpContext.Session.GetString(PendingEmailKey);

            if (string.IsNullOrWhiteSpace(email))
                return RedirectToAction(nameof(Register));

            var client = httpClientFactory.CreateClient("NZWalksApi");
            var response = await client.PostAsJsonAsync("api/Auth/ResendRegistrationEmailOtp", new { Email = email });

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await response.Content.ReadAsStringAsync();
                return View("ConfirmEmail", new OtpViewModel());
            }

            TempData["Success"] = "A new email verification OTP has been sent.";
            return RedirectToAction(nameof(ConfirmEmail));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendPhoneOtp()
        {
            var email = HttpContext.Session.GetString(PendingPhoneEmailKey);

            if (string.IsNullOrWhiteSpace(email))
                return RedirectToAction(nameof(Register));

            var client = httpClientFactory.CreateClient("NZWalksApi");
            var response = await client.PostAsJsonAsync("api/Auth/ResendPhoneOtp", new { Email = email });

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = await response.Content.ReadAsStringAsync();
                return View("ConfirmPhone", new OtpViewModel());
            }

            TempData["Success"] = "A new mobile verification OTP has been generated.";
            return RedirectToAction(nameof(ConfirmPhone));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendPasswordResetOtp()
        {
            var email = HttpContext.Session.GetString(PendingResetEmailKey);

            if (string.IsNullOrWhiteSpace(email))
                return RedirectToAction(nameof(ForgotPassword));

            var client = httpClientFactory.CreateClient("NZWalksApi");
            var response = await client.PostAsJsonAsync("api/Auth/ResendPasswordResetOtp", new { Email = email });

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Unable to process your request. Please try again.";
                return View("ResetPassword", new ResetPasswordViewModel());
            }

            TempData["Success"] = "If the account exists, a new password reset OTP has been sent.";
            return RedirectToAction(nameof(ResetPassword));
        }

    }
}