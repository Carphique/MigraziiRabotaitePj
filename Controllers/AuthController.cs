using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MigraziiRabotaitePj.Auth;
using MigraziiRabotaitePj.DTO;
using MigraziiRabotaitePj.Exceptions;
using MigraziiRabotaitePj.Services;
using MigraziiRabotaitePj.Data;

namespace MigraziiRabotaitePj.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly DataBase _db;

        public AuthController(
            UserManager<AppUser> userManager,
            ITokenService tokenService,
            DataBase db)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _db = db;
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

            var accessToken = await _tokenService.CreateAccessTokenAsync(user);

            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = Guid.NewGuid().ToString(),
                ExpireAtUtc = DateTime.UtcNow.AddDays(7),
                UserId = user.Id
            };

            _db.RefreshTokens.Add(refreshToken);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                accessToken,
                refreshToken = refreshToken.Token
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

            var accessToken = await _tokenService.CreateAccessTokenAsync(user);

            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = Guid.NewGuid().ToString(),
                ExpireAtUtc = DateTime.UtcNow.AddDays(7),
                UserId = user.Id
            };

            _db.RefreshTokens.Add(refreshToken);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                accessToken,
                refreshToken = refreshToken.Token
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
        {
            var token = await _db.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == dto.Token);

            if (token == null || token.IsRevoke || token.ExpireAtUtc < DateTime.UtcNow)
                throw new UnauthorizedAppException("Invalid refresh token");

            var newAccessToken = await _tokenService.CreateAccessTokenAsync(token.User);

            return Ok(new
            {
                accessToken = newAccessToken
            });
        }
    }
}