using DIContainer.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIContainer.Services
{
    public class UserService : IUserService
    {
        public void SayHello()
        {
            Console.WriteLine("Hello from UserService");
        }
    }
}
