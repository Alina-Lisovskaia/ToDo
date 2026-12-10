using Microsoft.AspNetCore.Mvc;
using ToDo.API.DTOs.User;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using ToDo.API.Models;
using ToDo.API.Service.User;
using ToDo.API.Service.Jwt;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ToDo.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : Controller
    {
        public IUserService UserItems { get; set; }
        private readonly IJwtService _jwtService;
        public UserController(IUserService userItems, IJwtService jwtService)
        {
            UserItems = userItems;
            _jwtService = jwtService;
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginUserDto item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.Login) || string.IsNullOrWhiteSpace(item.Password))
            {
                return BadRequest();
            }

            var user = UserItems.Login(item);
            if (user == null)
            {
                return Unauthorized();
            }

            var token = _jwtService.CreateToken(user);
            return new OkObjectResult(new { token });
        }
        [AllowAnonymous]
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterUserDto? item)
        {
            if (item == null)
            {
                return BadRequest();
            }

            return CreateAccount(new CreateUserDto
            {
                Login = item.Login,
                Password = item.Password,
                Role = UserRoles.User
            });
        }

        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
            {
                return Unauthorized();
            }

            var user = UserItems.Find(userId);
            if (user == null)
            {
                return Unauthorized();
            }

            return new OkObjectResult(new { user.Id_User, user.Login });
        }

        [HttpGet]
        [Authorize(Roles = UserRoles.Admin + "," + UserRoles.SuperAdmin)]
        public IEnumerable<UserItem> GetAll()
        {
            return UserItems.GetAll();
        }

        [HttpGet("{id}", Name = "GetUser")]
        public IActionResult GetById(int id)
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != id.ToString() &&
                !User.IsInRole(UserRoles.Admin) && !User.IsInRole(UserRoles.SuperAdmin))
            {
                return Forbid();
            }

            var item = UserItems.Find(id);
            if (item == null)
            {
                return NotFound();
            }
            return new OkObjectResult(item);
        }
        [Authorize(Roles = UserRoles.SuperAdmin)]
        [HttpPost]
        public IActionResult Create([FromBody] CreateUserDto? item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            if (item.Role is not (UserRoles.User or UserRoles.Admin))
            {
                return BadRequest("Role must be user or admin.");
            }

            return CreateAccount(item);
        }

        private IActionResult CreateAccount(CreateUserDto item)
        {
            if (string.IsNullOrWhiteSpace(item.Login) || string.IsNullOrWhiteSpace(item.Password))
            {
                return BadRequest();
            }

            var newItem = UserItems.Add(item);
            if (newItem == null)
            {
                return Problem("The requested role could not be resolved.");
            }

            return CreatedAtRoute("GetUser", new { id = newItem.Id_User }, newItem);
        }
        [HttpPatch("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateUserDto item)
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != id.ToString())
            {
                return Forbid();
            }

            if (item == null)
            {
                return BadRequest();
            }

            UserItem? newItem = UserItems.Update(id, item);
            if (newItem == null)
            {
                return NotFound();
            }
            return new OkObjectResult(newItem);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) != id.ToString())
            {
                return Forbid();
            }

            var todo = UserItems.Find(id);
            if (todo == null)
            {
                return NotFound();
            }
            UserItems.Remove(id);
            return new NoContentResult();
        }
    }
}
