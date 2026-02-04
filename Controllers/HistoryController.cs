using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestApi.Data;

namespace RestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class HistoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HistoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetHistory()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var history = await _context.RequestHistories
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.Timestamp)
                .Select(h => new
                {
                    h.Id,
                    h.Endpoint,
                    h.Method,
                    h.Parameters,
                    h.Timestamp
                })
                .ToListAsync();

            return Ok(history);
        }

        [HttpDelete]
        public async Task<IActionResult> ClearHistory()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var userHistory = await _context.RequestHistories
                .Where(h => h.UserId == userId)
                .ToListAsync();

            _context.RequestHistories.RemoveRange(userHistory);
            await _context.SaveChangesAsync();

            return Ok(new { message = "History cleared successfully" });
        }
    }
}