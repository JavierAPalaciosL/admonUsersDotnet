using clientes.Services;
using Microsoft.AspNetCore.Mvc;
using clientes.Models;
using clientes.dtos;

namespace clientes.Controllers
{

    [ApiController]
    [Route("users")]
    public class UserController : ControllerBase
    {

        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            this._userService = userService;
        }

        [HttpPost]
        public ActionResult<userCreatedDTO> createAnNewUser([FromBody] userCreatedDTO user)
        {
            this._userService.createAnUser(user);

            return Ok(user);
        }

        [HttpGet]
        public List<User> getAllUsers()
        {
            return this._userService.getAllUsers();
        }


    }
}
