using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shravan.API.Models.DTO;
using Shravan.API.Repositories;

namespace Shravan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly ItokenRepository tokenRepository;


        public AuthController(UserManager<IdentityUser> userManager, ItokenRepository TokenRepository)
        {
            this.userManager = userManager;
            tokenRepository = TokenRepository;
        }

        //Post: /api/Auth/Register

        [HttpPost]
        [Route ("Register")]

        public async Task<IActionResult> RegisterAsync([FromBody] RegisterRequestDto registerRequestDto) 
        {

            var identityUser = new IdentityUser 
            {
                UserName = registerRequestDto.Username,
                Email = registerRequestDto.Username,

            };

            var identityResult = await userManager.CreateAsync(identityUser, registerRequestDto.Password);

            if (identityResult.Succeeded) 
            {
                //Add roles to this user
                if (registerRequestDto.Roles != null && registerRequestDto.Roles.Any()) 
                {
                    identityResult = await userManager.AddToRolesAsync(identityUser, registerRequestDto.Roles);

                    if (identityResult.Succeeded) 
                    {
                        return Ok("User Was Registered! Please Login");
                    }
                }
            }
            return BadRequest("Something Went Wrong");

        }


        //post : /api/auth/login

        [HttpPost]
        [Route("Login")]

        public async Task<IActionResult> Login([FromBody]LoginRequestDto loginRequestDto) 
        {

            var user = await userManager.FindByEmailAsync(loginRequestDto.Username);

            if (user != null) 
            {
                var checkPasswordResult = await userManager.CheckPasswordAsync(user, loginRequestDto.Password);

                if (checkPasswordResult)
                {
                    //Get roles for this user

                    var roles = await userManager.GetRolesAsync(user);

                    //Create Token

                    if (roles != null) 
                    {
                        var jwtToken = tokenRepository.CreateJWTToken(user, roles.ToList());

                        var response = new LoginResponseDto
                        {
                            JwtToken = jwtToken
                        };

                        return Ok(response);
                    }
                    

                }
            }

            return BadRequest("Username or Password incorrect");
        }
    }
}
