using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CognitiveServices.Speech.Transcription;
using Silent_Voice.DTOs.Sign;
using Silent_Voice.Services.Interfaces;
using System;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Silent_Voice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SignController : ControllerBase
    {
        private readonly ISignService _signService;
        private readonly IHttpClientFactory _httpClientFactory;


        public SignController(ISignService signService, IHttpClientFactory httpClientFactory)
        {
            _signService = signService;
            _httpClientFactory = httpClientFactory;
        }

        
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated." });

                var history = await _signService.GetUserSignHistoryAsync(userId);
                return Ok(history);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSignById(int id)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated." });

                var sign = await _signService.GetSignByIdAsync(id, userId);
                return Ok(sign);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSign(int id)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated." });

                var deleted = await _signService.DeleteSignAsync(id, userId);

                if (!deleted)
                    return NotFound(new { message = "Sign record not found." });

                return Ok(new { message = "Sign record deleted successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        
        [HttpPost("save")]
        public async Task<IActionResult> SaveSignSentence([FromBody] SaveSignDto dto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated." });

                if (string.IsNullOrWhiteSpace(dto.SentenceEn))
                    return BadRequest(new { message = "Sentence is empty." });

                var result = await _signService.SaveSignSentenceAsync(dto.SentenceEn, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message,
                    stack = ex.StackTrace  
                });
            }
        }
    }
}