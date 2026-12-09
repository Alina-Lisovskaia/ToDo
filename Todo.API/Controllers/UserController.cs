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
        public IEnumerable<UserItem> GetAll()
        {
            return UserItems.GetAll();
        }

        [HttpGet("{id}", Name = "GetUser")]
        public IActionResult GetById(int id)
        {
            var item = UserItems.Find(id);
            if (item == null)
            {
                return NotFound();
            }
            return new OkObjectResult(item);
        }
        [AllowAnonymous]
        [HttpPost]
        public IActionResult Create([FromBody] CreateUserDto item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.Login) || string.IsNullOrWhiteSpace(item.Password))
            {
                return BadRequest();
            }
            UserItem newItem = UserItems.Add(item);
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
