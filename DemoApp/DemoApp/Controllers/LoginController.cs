using DemoApp.Business.Interfaces;
using DemoApp.Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace DemoApp.Api.Controllers
{
    [ApiController]
    [Route("/api/[action]")]
    public class LoginController : Controller
    {

        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService) 
        {
            _loginService = loginService;
        }

        
        // Authenticate user - Login
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Login(string email, string password)
        {
            var response = await _loginService.AuthenticateUser(email, password);

            return Ok(response);
        }
    }
}
