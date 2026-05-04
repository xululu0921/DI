using DIContainer.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIContainer.Services
{
    public class OrderService2
    {
        private readonly IUserService _userService;

        public OrderService2(IUserService userService)
        {
            _userService = userService;
        }

        public void Run()
        {
            _userService.SayHello();
        }
    }
}
