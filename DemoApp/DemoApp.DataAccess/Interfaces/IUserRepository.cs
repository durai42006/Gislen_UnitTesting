using DemoApp.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApp.DataAccess.Interfaces
{


    public interface IUserRepository
    {
        Task<User> GetUserByMail(string email);

        Task UpdateUser(User user);
    }
}
