using DemoApp.Api;
using DemoApp.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApp.Business.Interfaces
{
    public interface ILoginService
    {
        Task<string> AuthenticateUser(string username, string password);
    }
}
