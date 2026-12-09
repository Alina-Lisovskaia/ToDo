using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDo.API.DTOs.Status;
using ToDo.API.Models;
using ToDo.API.Service.Status;

namespace ToDo.API.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class StatusController : Controller
    {
        public IStatusService StatusItems { get; set; }
        public StatusController(IStatusService statusItems)
        {
            StatusItems = statusItems;
        }
        [HttpGet]
        public IEnumerable<StatusItem> GetAll()
        {
            return StatusItems.GetAll();
        }

        [HttpGet("{id}", Name = "GetStatus")]
        public IActionResult GetById(int id)
        {
            var item = StatusItems.Find(id);
            if (item == null)
            {
                return NotFound();
            }
            return new OkObjectResult(item);
        }
        [HttpPost]
        public IActionResult Create([FromBody] CreateStatusDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            StatusItem newItem = StatusItems.Add(item);
            return CreatedAtRoute("GetStatus", new { id = newItem.Id_Status }, newItem);
        }
        [HttpPatch("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateStatusDto item)
        {
            if (item == null)
            {
                return BadRequest();
            }

            StatusItem? newItem = StatusItems.Update(id, item);
            if (newItem == null)
            {
                return NotFound();
            }
            return new OkObjectResult(newItem);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = StatusItems.Remove(id);
            if (item == null)
            {
                return NotFound();
            }
            return new NoContentResult();
        }
    }
}
