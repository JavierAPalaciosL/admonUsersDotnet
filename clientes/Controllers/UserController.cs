using clientes.Services;
using Microsoft.AspNetCore.Mvc;
using clientes.Models;

namespace clientes.Controllers
{

    [ApiController]
    [Route("users")]
    public class UserController
    {

        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            this._userService = userService;
        }

        [HttpGet]
        public List<User> getAllUsers()
        {
            return this._userService.getAllUsers();
        }


    }
}
