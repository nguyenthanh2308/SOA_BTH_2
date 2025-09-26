using HelloApi.Data;
using HelloApi.Models;
using HelloApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelloApi.Controllers
{
    [ApiController]
    [Route("")]
    public class AuthController : ControllerBase
    {
        private readonly TokenService _tokenService;
        public AuthController(TokenService tokenService) => _tokenService = tokenService;

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            var user = FakeUserRepo.Users
                .FirstOrDefault(u => u.UserName == req.UserName && u.Password == req.Password);
            if (user == null) return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu" });

            var token = _tokenService.CreateToken(user.IdUser.ToString(), user.UserName);
            user.Token = token; // lưu tạm
            return Ok(new { token });
        }

        [HttpGet("auth")]
        [Authorize]
        public IActionResult AuthCheck()
        {
            var name = User.Identity?.Name ?? User.Claims.FirstOrDefault(c => c.Type == "unique_name")?.Value;
            return Ok(new { authenticated = true, user = name });
        }
    }
}
