using Microsoft.AspNetCore.Mvc;

namespace UserApplication.API.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
