using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoItems_Net9.Data;
using TodoItems_Net9.Models;
using Microsoft.AspNetCore.SignalR;
using TodoItems_Net9.Hubs;

namespace TodoItems_Net9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoItemsController : ControllerBase
    {
        private readonly TodoContext _context;
        private readonly ILogger<TodoItemsController> _logger;
        private readonly IHubContext<TodoHub> _hubContext;

        public TodoItemsController(TodoContext context, ILogger<TodoItemsController> logger, IHubContext<TodoHub> hubContext)
        {
            this._context = context;
            this._logger = logger;
            this._hubContext = hubContext;
        }

        // GET: api/GetTodoItems?userName=...
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoItem>>> GetTodoItems(string userName = "Default User")
        {
            _logger.LogInformation($"[{userName}] Hentede alle todo-items.");
            
            return await _context.LTPE_TodoItems.ToListAsync();
        }

        // GET: api/GetTodoItem?id=/userName=...
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItem>> GetTodoItem(long id, string userName)
        {
            // Finder todo-elementet i databasen baseret på det medsendte ID
            var todoItem = await _context.LTPE_TodoItems.FindAsync(id);

            // Tjekker om elementet blev fundet
            if (todoItem == null)
            {
                _logger.LogWarning($"[{userName}] Todo-item med ID: {id} blev ikke fundet.");
                return NotFound(); // Returnerer en 404 Not Found-fejl
            }

            // Logning af operationen
            _logger.LogInformation($"[{userName}] Hentede et enkelt todo-item med ID: {id}.");

            // Returnerer det fundne element
            return todoItem;
        }

        // POST: api/TodoItems?userName=...
        [HttpPost]
        public async Task<ActionResult<TodoItem>> PostTodoItem(TodoItem todoItem, string userName = "Default User")
        {
            _context.LTPE_TodoItems.Add(todoItem);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"[{userName}] Tilføjede todo-item med ID: {todoItem.Id}.");
            await _hubContext.Clients.All.SendAsync("ReceiveMessage", userName, "added");

            return CreatedAtAction(nameof(GetTodoItems), new { id = todoItem.Id }, todoItem);
        }

        // PUT: api/TodoItems/{id}?userName=...
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTodoItem(long id, TodoItem todoItem, string userName = "Default User")
        {
            if (id != todoItem.Id)
            {
                _logger.LogWarning($"[{userName}] Forsøgte at opdatere forkert todo-item ID.");
                return BadRequest();
            }

            _context.Entry(todoItem).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            _logger.LogInformation($"[{userName}] Opdaterede todo-item med ID: {todoItem.Id}.");
            await _hubContext.Clients.All.SendAsync("ReceiveMessage", userName, "updated");

            return NoContent();
        }

        // DELETE: api/TodoItems/{id}?userName=...
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoItem(long id, string userName = "Default User")
        {
            var todoItem = await _context.LTPE_TodoItems.FindAsync(id);
            if (todoItem == null)
            {
                _logger.LogWarning($"[{userName}] Forsøgte at slette ikke-eksisterende todo-item med ID: {id}.");
                return NotFound();
            }

            _context.LTPE_TodoItems.Remove(todoItem);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"[{userName}] Slettede todo-item med ID: {id}.");
            await _hubContext.Clients.All.SendAsync("ReceiveMessage", userName, "deleted");

            return NoContent();
        }
    }
}
