using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestApi.Data;
using RestApi.Models;
using RestApi.Services;

namespace RestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class TextsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly VigenereService _vigenereService;

        public TextsController(ApplicationDbContext context, VigenereService vigenereService)
        {
            _context = context;
            _vigenereService = vigenereService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTexts()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var texts = await _context.Texts
                .Where(t => t.UserId == userId)
                .ToListAsync();

            await LogRequestAsync(userId, "GET", "/texts");

            return Ok(texts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetText(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var text = await _context.Texts
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (text == null)
                return NotFound(new { message = "Text not found" });

            await LogRequestAsync(userId, "GET", $"/texts/{id}");

            return Ok(text);
        }

        [HttpPost]
        public async Task<IActionResult> CreateText([FromBody] TextModel text)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            
            text.UserId = userId;
            text.CreatedAt = DateTime.UtcNow;
            
            _context.Texts.Add(text);
            await _context.SaveChangesAsync();

            await LogRequestAsync(userId, "POST", "/texts", $"Title: {text.Title}");

            return CreatedAtAction(nameof(GetText), new { id = text.Id }, text);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateText(int id, [FromBody] TextModel updatedText)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var text = await _context.Texts
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (text == null)
                return NotFound(new { message = "Text not found" });

            if (!string.IsNullOrEmpty(updatedText.Title))
                text.Title = updatedText.Title;
                
            if (!string.IsNullOrEmpty(updatedText.Content))
                text.Content = updatedText.Content;
                
            text.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await LogRequestAsync(userId, "PATCH", $"/texts/{id}", $"Title: {updatedText.Title}");

            return Ok(text);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteText(int id)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var text = await _context.Texts
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (text == null)
                return NotFound(new { message = "Text not found" });

            _context.Texts.Remove(text);
            await _context.SaveChangesAsync();

            await LogRequestAsync(userId, "DELETE", $"/texts/{id}");

            return NoContent();
        }

        [HttpPost("encrypt")]
        public async Task<IActionResult> EncryptText([FromBody] EncryptionRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            
            try
            {
                var encrypted = _vigenereService.Encrypt(request.Text, request.Key);
                
                await LogRequestAsync(userId, "POST", "/texts/encrypt", 
                    $"Text length: {request.Text.Length}, Key: {request.Key}");

                return Ok(new 
                { 
                    OriginalText = request.Text, 
                    Key = request.Key, 
                    EncryptedText = encrypted 
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("decrypt")]
        public async Task<IActionResult> DecryptText([FromBody] EncryptionRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            
            try
            {
                var decrypted = _vigenereService.Decrypt(request.Text, request.Key);
                
                await LogRequestAsync(userId, "POST", "/texts/decrypt", 
                    $"Text length: {request.Text.Length}, Key: {request.Key}");

                return Ok(new 
                { 
                    EncryptedText = request.Text, 
                    Key = request.Key, 
                    DecryptedText = decrypted 
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private async Task LogRequestAsync(int userId, string method, string endpoint, string parameters = null)
        {
            var history = new RequestHistory
            {
                UserId = userId,
                Endpoint = endpoint,
                Method = method,
                Parameters = parameters,
                Timestamp = DateTime.UtcNow
            };
            
            _context.RequestHistories.Add(history);
            await _context.SaveChangesAsync();
        }
    }
}