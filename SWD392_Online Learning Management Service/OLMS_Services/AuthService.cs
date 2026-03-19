using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using OLMS_Entities.Models;
using OLMS_Prepositories;
using OLMS_Services.DTOs;
using OLMS_Services.Utils;

namespace OLMS_Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
        }

        public string Register(RegisterRequestDTO request)
        {
            // Kiểm tra email duy nhất
            if (_userRepo.GetUserByEmail(request.Email) != null)
                return "Email đã tồn tại trong hệ thống!";

            var newUser = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                Password = HashHelper.GetMD5Hash(request.Password), // Mã hóa MD5
                PhoneNumber = request.PhoneNumber,
                Role = "Student", // Gán mặc định role
                Status = "Active",
                CreatedAt = DateTime.Now
            };

            var newStudent = new Student
            {
                // Sinh mã học viên ngẫu nhiên (hoặc bạn có thể đổi logic)
                StudentCode = "ST" + DateTime.Now.Ticks.ToString().Substring(10),
                Gpa = 0.0
            };

            bool isSuccess = _userRepo.CreateStudentAccount(newUser, newStudent);
            return isSuccess ? "Success" : "Đăng ký thất bại do lỗi cơ sở dữ liệu!";
        }

        public string? Login(LoginRequestDTO request)
        {
            var hashPassword = HashHelper.GetMD5Hash(request.Password);
            var user = _userRepo.GetUserByEmailAndPassword(request.Email, hashPassword);

            if (user == null || user.Status != "Active")
                return null;

            return GenerateJwtToken(user);
        }

        private string GenerateJwtToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim("UserId", user.UserId.ToString()),
                new Claim(ClaimTypes.Role, user.Role), // Dùng để phân quyền
                new Claim(ClaimTypes.Name, user.FullName)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(120),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public UserProfileResponseDTO? GetProfile(int userId)
        {
            var user = _userRepo.GetUserById(userId);
            if (user == null) return null;
            return new UserProfileResponseDTO
            {
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role
            };
        }

        public string UpdateProfile(int userId, UpdateProfileRequestDTO request)
        {
            var user = _userRepo.GetUserById(userId);
            if (user == null) return "User không tồn tại.";

            user.FullName = request.FullName;
            user.PhoneNumber = request.Phone;
            // user.Address = request.Address; (Nếu DB có field này)

            return _userRepo.UpdateUser(user) ? "Success" : "Lỗi cập nhật.";
        }

        public string ChangePassword(int userId, ChangePasswordRequestDTO request)
        {
            var user = _userRepo.GetUserById(userId);
            if (user == null) return "User không tồn tại.";

            if (user.Password != HashHelper.GetMD5Hash(request.OldPassword))
                return "Mật khẩu cũ không chính xác.";

            user.Password = HashHelper.GetMD5Hash(request.NewPassword);
            return _userRepo.UpdateUser(user) ? "Success" : "Lỗi cập nhật mật khẩu.";
        }
    }
}