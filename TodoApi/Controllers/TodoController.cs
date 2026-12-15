using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController(TodoContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetTodoItems() =>
        await context.TodoItems.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItem>> GetTodoItem(long id)
    {
        var item = await context.TodoItems.FindAsync(id);

        return item is null ? NotFound() : item;
    }

    [HttpPost]
    public async Task<ActionResult<TodoItem>> PostTodoItem(TodoItemInput input)
    {
        var item = new TodoItem { Name = input.Name, IsComplete = input.IsComplete };
        context.TodoItems.Add(item);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTodoItem), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutTodoItem(long id, TodoItemInput input)
    {
        if (id != input.Id)
        {
            return BadRequest();
        }

        var item = await context.TodoItems.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        item.Name = input.Name;
        item.IsComplete = input.IsComplete;
        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<TodoItem>> DeleteTodoItem(long id)
    {
        var item = await context.TodoItems.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        context.TodoItems.Remove(item);
        await context.SaveChangesAsync();

        return item;
    }
}
