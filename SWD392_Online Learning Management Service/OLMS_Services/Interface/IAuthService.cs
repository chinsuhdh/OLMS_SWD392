using OLMS_Services.DTOs;

namespace OLMS_Services
{
    public interface IAuthService
    {
        string? Login(LoginRequestDTO request);
        string Register(RegisterRequestDTO request);

        UserProfileResponseDTO? GetProfile(int userId);
        string UpdateProfile(int userId, UpdateProfileRequestDTO request);
        string ChangePassword(int userId, ChangePasswordRequestDTO request);
    }
}