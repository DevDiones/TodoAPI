using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoAPI.Dtos;
using TodoAPI.Models;
using TodoAPI.Services;

namespace TodoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController(ITodoService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Todo>>> GetAllTodoItems()
        {
           return Ok(await service.GetAllTodosAsync());
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<Todo>> GetTodoItem(int id)
        {
            var todo = await service.GetTodoByIdAsync(id);
            if (todo is null)
            {
                return NotFound();
            }
            return Ok(todo);
        }

        [HttpPost]
        public async Task<ActionResult<Todo>> CreateTodoItem([FromBody] CreateTodoRequest todoRequest)
        {
            var createdTodo = await service.CreateTodoAsync(todoRequest);
            return CreatedAtAction(nameof(GetTodoItem), new { id = createdTodo.Id }, createdTodo);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Todo>> UpdateTodoItem(int id, [FromBody] UpdateTodoRequest todoRequest)
        {
            var updatedTodo = await service.UpdateTodoAsync(id, todoRequest);
            if (updatedTodo is null)
            {
                return NotFound();
            }
            return Ok(updatedTodo);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoItem(int id)
        {
            var isDeleted = await service.DeleteTodoAsync(id);
            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
