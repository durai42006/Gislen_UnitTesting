using MyRegistrationApp.DTO;
using MyRegistrationApp.Models;
using MyRegistrationApp.Repositories;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MyRegistrationApp.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository) 
        {
            _userRepository = userRepository;
        }

        static string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*()_+{}:;?<>]).{8,}$";

        public async Task<string> Register(UserDTO userDTO)
        {
            var userbyMail = await _userRepository.GetUserByMail(userDTO.email);
            var userbyUserName = await _userRepository.GetUserByMail(userDTO.userName);
            var isMail = ValidateMail(userDTO.email);
            var userAge = DateTime.Now.Year -  userDTO.dob.Year;

            if (userbyUserName != null)
            {
                return "Username already taken. Please choose another.";
            }
            else if (!isMail)
            {
                return "Invalid email format.";
            }
            else if (userbyMail != null)
            {
                return "Email already registered.";
            }
            else if(userDTO.password.Length<8)
            {
                return "Password must be at least 8 characters.";
            }
            else if (!Regex.IsMatch(userDTO.password,pattern))
            {
                return "Password does not meet security requirements.";
            }
            else if(userAge<18)
            {
                return "You must be 18 years or older to register.";
            }

            Random random = new Random();
            var result = "";

            for(int i=0;i<6;i++)
            {
                result += random.Next(1, 10);
            }


            var newUser = new User
            {
                FirstName = userDTO.FirstName,
                LastName = userDTO.LastName,
                UserName = userDTO.LastName,
                Password = userDTO.password,
                Email = userDTO.email,
                DateOfBirth = userDTO.dob,
                IsEmailVerified = false,
                IsActive = false,
                CreatedAt = DateTime.Now,
                VerificationCode = result

            };
            
            // ToDo : Call the repo method to register
            
            return "Registered";


        }


        // TODO : Complete this method
        public async Task<string> VerifyEmail(string email)
        {
            return "Pending";
        }

        private bool ValidateMail(string mail)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(mail, pattern);
        }
        
    }
}
