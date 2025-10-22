using MyRegistrationApp.Models;

namespace MyRegistrationApp.Repositories
{
    public class UserRepository : IUserRepository
    {
       public async Task<User?> GetUserByMail(string mail)
        {
            return new User() { };
        }

       public async Task<User?> GetUserByUsername(string username)
        {
            return new User() { };
        }
}
}
