using MyRegistrationApp.DTO;

namespace MyRegistrationApp.Services
{
    public interface IUserService
    {
        Task<string> Register(UserDTO userDTO);

        Task<string> VerifyEmail(string email);
    }
}
