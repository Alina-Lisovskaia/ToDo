using Microsoft.AspNetCore.Mvc;
using ToDo.API.DTOs.Categories;
using ToDo.API.Models;
using ToDo.API.Service.Categories;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ToDo.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class CategoriesController : Controller 
    {
        public ICategoriesService CategoriesItems { get; set; }
        public CategoriesController(ICategoriesService categoriesItems)
        {
            CategoriesItems = categoriesItems;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            return new OkObjectResult(CategoriesItems.GetAll(userId));
        }

        [HttpGet("{id}", Name = "GetCategories")]
        public IActionResult GetById(int id)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            var item = CategoriesItems.Find(id, userId);
            if (item == null)
            {
                return NotFound();
            }
            return new OkObjectResult(item);
        }
        [HttpPost]
        public IActionResult Create([FromBody] CreateCategoriesDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            CategoriesItem newItem = CategoriesItems.Add(item, userId);
            return CreatedAtRoute("GetCategories", new { id = newItem.Id_Categories }, newItem);
        }
        [HttpPatch("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateCategoriesDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }

            if (!TryGetUserId(out int userId))
            {
                return Unauthorized();
            }

            CategoriesItem? newItem = CategoriesItems.Update(id, item, userId);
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

            var item = CategoriesItems.Remove(id, userId);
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
