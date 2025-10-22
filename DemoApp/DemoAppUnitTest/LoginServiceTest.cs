using Bogus;
using DemoApp.Api;
using DemoApp.Business.Interfaces;
using DemoApp.Business.Services;
using DemoApp.DataAccess.Interfaces;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoAppUnitTest
{
    
    public class LoginServiceTest
    {
        private readonly Mock<IUserRepository> _userMockRepo;
        private readonly Faker<User> _userFaker;
        private readonly ILoginService _loginService;

        public LoginServiceTest(ILoginService loginService) 
        {

            _loginService = loginService;
            _userMockRepo = new Mock<IUserRepository> ();
            _userFaker = new Faker<User>()
                .RuleFor(u => u.Id, f => f.IndexFaker)
                .RuleFor(u => u.FirstName, f => f.Name.FirstName())
                .RuleFor(u => u.LastName, f => f.Name.LastName())
                .RuleFor(u => u.UserName, f => f.Person.UserName)
                .RuleFor(u => u.Password, "Durai@2003")
                .RuleFor(u => u.Email, f => f.Internet.Email());


        }

        [Fact]
        public async Task Authenticate_UserExistence_ShouldBeNUll()
        {
            // Arrange
            var mail = "durai@gmail.com";
            var password = "Durai@2003";
            var expected = "User not found";

            // Act
            var result = _loginService.AuthenticateUser(mail, password);

            // Assert
            result.Should().Be(expected);
          
        }
    }
}
