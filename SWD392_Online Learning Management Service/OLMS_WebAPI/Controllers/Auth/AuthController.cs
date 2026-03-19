using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OLMS_Services;
using OLMS_Services.DTOs;

namespace OLMS_WebAPI.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Register([FromBody] RegisterRequestDTO request)
        {
            var result = _authService.Register(request);
            if (result != "Success")
            {
                return BadRequest(new { message = result });
            }
            return Ok(new { message = "Đăng ký thành công!" });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequestDTO request)
        {
            var token = _authService.Login(request);
            if (token == null)
            {
                return Unauthorized(new { message = "Sai email, mật khẩu hoặc tài khoản đã bị khóa!" });
            }

            return Ok(new { token = token, message = "Đăng nhập thành công!" });
        }

        // ==========================================
        //         QUẢN LÝ HỒ SƠ (PROFILE)
        // ==========================================

        [HttpGet("profile")]
        [Authorize] // Phải có token mới lấy được profile
        public IActionResult GetProfile()
        {
            // Lấy UserId từ Token Claim
            var userId = int.Parse(User.FindFirst("UserId")!.Value);

            var profile = _authService.GetProfile(userId);
            if (profile == null) return NotFound(new { message = "Không tìm thấy thông tin." });

            return Ok(profile);
        }

        [HttpPut("profile")]
        [Authorize]
        public IActionResult UpdateProfile([FromBody] UpdateProfileRequestDTO request)
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);

            var result = _authService.UpdateProfile(userId, request);
            if (result != "Success") return BadRequest(new { message = result });

            return Ok(new { message = "Cập nhật hồ sơ thành công!" });
        }

        [HttpPut("change-password")]
        [Authorize]
        public IActionResult ChangePassword([FromBody] ChangePasswordRequestDTO request)
        {
            var userId = int.Parse(User.FindFirst("UserId")!.Value);

            var result = _authService.ChangePassword(userId, request);
            if (result != "Success") return BadRequest(new { message = result });

            return Ok(new { message = "Đổi mật khẩu thành công!" });
        }
    }
}