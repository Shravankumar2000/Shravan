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

        public AuthController (IHttpClientFactory httpClientFactory) 
        {
            this.httpClientFactory = httpClientFactory;
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]

        public async Task<IActionResult> Login(LoginViewModel model) 
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = httpClientFactory.CreateClient("NZWalksApi");

            var request = new HttpRequestMessage(HttpMethod.Post, "api/Auth/Login")
            {
                Content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")
            };

            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
                if (loginResponse is not null && !string.IsNullOrEmpty(loginResponse.JwtToken))
                {
                    HttpContext.Session.SetString("JWToken", loginResponse.JwtToken);
                    HttpContext.Session.SetString("UserEmail", model.Username);

                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(loginResponse.JwtToken);
                    var roles = jwtToken.Claims
                        .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
                        .Select(c => c.Value)
                        .ToList();

                    HttpContext.Session.SetString("UserRoles", string.Join(",", roles));

                    return RedirectToAction("Index", "Regions");
                }
            }

            ViewBag.Error = "Invalid username or password.";
            return View(model);


        }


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
                ViewBag.Error = "Please enter valid details and select at least one role (Reader or Writer).";
                return View(model);
            }

            var client = httpClientFactory.CreateClient("NZWalksApi");

            var request = new HttpRequestMessage(HttpMethod.Post, "api/Auth/Register")
            {
                Content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")
            };


            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Registration successful! Please login.";
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.Error = "Registration failed. User may already exist.";
            return View(model);

        }


        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }


    }
}
