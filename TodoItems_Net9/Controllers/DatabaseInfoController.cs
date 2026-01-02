using TodoItems_Net9.Data;
using TodoItems_Net9.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TodoItems_Net9.Models;

namespace TodoItems_Net9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DatabaseInfoController : ControllerBase
    {
        private readonly TodoContext _context;
        private readonly ILogger<DatabaseInfoController> _logger;
        private readonly IHubContext<TodoHub> _hubContext;

        public DatabaseInfoController(TodoContext context, ILogger<DatabaseInfoController> logger, IHubContext<TodoHub> hubContext)
        {
            _context = context;
            _logger = logger;
            _hubContext = hubContext;
        }

        [HttpGet]
        public async Task <IActionResult> GetDatabaseInfo()
        {
            // Hent forbindelsesstrengen fra DbContext
            var connectionString = _context.Database.GetDbConnection().ConnectionString;

            // Brug SqlConnectionStringBuilder til at parse strengen
            var builder = new SqlConnectionStringBuilder(connectionString);

            _logger.LogInformation("Hentede Database Informationer.");

            // Returner informationen
            return Ok(new
            {
                server = builder.DataSource,
                database = builder.InitialCatalog
            });
        }
    }
}
