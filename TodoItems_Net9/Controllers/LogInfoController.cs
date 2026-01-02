using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TodoItems_Net9.Data;
using TodoItems_Net9.Hubs;
using TodoItems_Net9.Models;

namespace TodoItems_Net9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogInfoController : ControllerBase
    {
        private readonly TodoContext _context;
        private readonly ILogger<LogInfoController> _logger;
        private readonly IHubContext<TodoHub> _hubContext;

        public LogInfoController(TodoContext context, ILogger<LogInfoController> logger, IHubContext<TodoHub> hubContext)
        {
            _context = context;
            _logger = logger;
            _hubContext = hubContext;
        }

        // GET: api/GetLogInfoItems?userName=...
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LogInfo>>> GetLogInfoItems(string userName = "Default User")
        {
            _logger.LogInformation($"[{userName}] Hentede alle LogInfo-items.");

            //LogInfo LogInfoObject = new LogInfo();
            //LogInfoObject.LogInfoUserName = userName;
            //LogInfoObject.LogInfoDescription = $"LogInfo Items læst af {userName}";
            //_context.LogInfoes.Add(LogInfoObject);
            //await _context.SaveChangesAsync();

            return await _context.LogInfoes.ToListAsync();
        }

        // GET: api/GetLogInfoItem? id=/userName=.
        [HttpGet("{id}")]
        public async Task<ActionResult<LogInfo>> GetLogInfoItem(long id, string userName)
        {
            // Logning af operationen
            _logger.LogInformation($"[{userName}] Hentede et enkelt todo-item med ID: {id}.");

            // Finder todo-elementet i databasen baseret på det medsendte ID
            var LogInfoItem = await _context.LogInfoes.FindAsync(id);

            // Tjekker om elementet blev fundet
            if (LogInfoItem == null)
            {
                _logger.LogWarning($"[{userName}] LogInfo-item med ID: {id} blev ikke fundet.");
                return NotFound(); // Returnerer en 404 Not Found-fejl
            }

            //LogInfo LogInfoObject = new LogInfo();
            //LogInfoObject.LogInfoUserName = userName;
            //LogInfoObject.LogInfoDescription = $"LogInfo Item med Id: {id} læst af {userName}";
            //_context.LogInfoes.Add(LogInfoObject);
            //await _context.SaveChangesAsync();

            // Returnerer det fundne element
            return LogInfoItem;
        }
    }
}
