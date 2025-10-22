using DemoApp.Api;
using DemoApp.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApp.DataAccess.Repositories
{
    

    public  class UserRepository : IUserRepository
    {

        private readonly MainDbContext _dbContext;


        public UserRepository(MainDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<User> GetUserByMail(string userMail)
        {
            return  _dbContext.Users.FirstOrDefault(user => user.Email == userMail);
        }

        public async Task UpdateUser(User user)
        {
            _dbContext.Users.Update(user);
            _dbContext.SaveChangesAsync();
        }
    }
}
