using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MigraziiRabotaitePj.Auth;
using MigraziiRabotaitePj.DTO;
using MigraziiRabotaitePj.Services;

namespace MigraziiRabotaitePj.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;

        public AuthController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var exist = await _userManager.FindByEmailAsync(dto.Email);

            if (exist != null)
                throw new ConflictException("User already exists");

            var user = new AppUser
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                UserName = dto.UserName
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                throw new ArgumentException("Registration failed");

            return StatusCode(201, new
            {
                user.Id,
                user.Email,
                user.UserName
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
                throw new UnauthorizedAppException("Invalid credentials");

            var check = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!check)
                throw new UnauthorizedAppException("Invalid credentials");

            return Ok(new
            {
                accessToken = Guid.NewGuid().ToString(),
                expiresIn = 3600
            });
        }
    }
}
