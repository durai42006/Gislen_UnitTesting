using DemoApp.Business.DTO;
using DemoApp.Business.Interfaces;
using DemoApp.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApp.Business.Services
{
    public class LoginService : ILoginService
    {
        private readonly IUserRepository _userRepository;

        public LoginService(IUserRepository userRepository) 
        {
            _userRepository = userRepository;
        }
        public async Task<string> AuthenticateUser(string userMail, string password)
        {
             var user = await _userRepository.GetUserByMail(userMail);


            if (user == null)
            {
                user.FailedAttempts += 1;
                await _userRepository.UpdateUser(user);
                return "User not found";
            }

            else if(user.UserState != 2)
            {
                user.FailedAttempts += 1;
                await _userRepository.UpdateUser(user);
                return $"Login failed. User is in {user.UserState} state";
            }

            else if(user.IsEmailVerified == false)
            {
                user.FailedAttempts += 1;
                await _userRepository.UpdateUser(user);
                return "Please verify your email before signing in";
            }


            else if (user.IsLocked == true)
            {
                var lockedDay = user.LastFailedAttempt.Value.Date.AddDays(1);
                if (lockedDay == DateTime.Now)
                {
                    user.IsLocked = false;
                    user.FailedAttempts = 0;
                    await _userRepository.UpdateUser(user);

                    if (password == user.Password)
                    {
                        user.FailedAttempts += 1;
                        await _userRepository.UpdateUser(user);
                        return "Email or Password is incorrect";
                    }

                    return "Login Success";
                }
                else
                {
                    return $"Your account is locked. Try again after {lockedDay}";
                }
            }

            else if(user.FailedAttempts >= user.MaxFailedAttempt)
            {
                user.IsLocked = true;
                user.LastFailedAttempt = DateTime.Now;
                return "Your account is locked";
            }

            else if(password != user.Password)
            {
                user.FailedAttempts += 1;
                await _userRepository.UpdateUser(user);
                return "Email or Password is incorrect";
            }

            return "Login Success";

            
        }
    }
}
