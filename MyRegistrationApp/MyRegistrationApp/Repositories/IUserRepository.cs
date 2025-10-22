using MyRegistrationApp.Models;

namespace MyRegistrationApp.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserByMail(string mail);

        Task<User?> GetUserByUsername(string username);
    }
}
