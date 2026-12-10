using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using ToDo.API.Models;
using ToDo.API.Service.Todo;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ToDo.API.DTOs.Todo;

namespace ToDo.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class TodoController : Controller
    {
        public ITodoService TodoItems { get; set; }
        public TodoController(ITodoService todoItems)
        {
            TodoItems = todoItems;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            return new OkObjectResult(TodoItems.GetAll(userId));
        }

        [HttpGet("{id}", Name = "GetTodo")]
        public IActionResult GetById(int id)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            var item = TodoItems.Find(id, userId);
            if(item == null)
            {
                return NotFound();
            }
            return new OkObjectResult(item);
        }
        [HttpPost]
        public IActionResult Create([FromBody] CreateTodoDTO item)
        {
            if(item == null)
            {
                return BadRequest();
            }
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            TodoItem? newItem = TodoItems.Add(item, userId);
            if (newItem == null)
            {
                return NotFound();
            }

            return CreatedAtRoute("GetTodo", new { id = newItem.Id_Tasks }, newItem);
        }
        [HttpPatch("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateTodoDTO item)
        {
            if (item == null)
            {
                return BadRequest();
            }
           
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            TodoItem? newItem = TodoItems.Update(id, item, userId);
            if (newItem == null)
            {
                return NotFound();
            }
            return new OkObjectResult(newItem);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            var item = TodoItems.Remove(id, userId);
            if (item == null)
            {
                return NotFound();
            }
            return new NoContentResult();
        }

        private bool TryGetUserId(out int userId)
        {
            return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId) && userId > 0;
        }
    }
}
