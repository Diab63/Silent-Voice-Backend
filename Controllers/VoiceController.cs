using System;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Silent_Voice.DTOs.Voice;
using Silent_Voice.Services.Interfaces;

namespace Silent_Voice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class VoiceController : ControllerBase
    {
        private readonly IVoiceService _voiceService;

        public VoiceController(IVoiceService voiceService)
        {
            _voiceService = voiceService;
        }
        
        [HttpPost("transcribe")]
        public async Task<IActionResult> TranscribeAudio([FromForm] IFormFile audioFile, [FromForm] string language)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated." });

                if (language != "en" && language != "ar")
                    return BadRequest(new { message = "Language must be 'en' or 'ar'." });

                var result = await _voiceService.TranscribeAudioAsync(audioFile, language, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated." });

                var history = await _voiceService.GetUserVoiceHistoryAsync(userId);
                return Ok(history);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetVoiceById(int id)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated." });

                var voice = await _voiceService.GetVoiceByIdAsync(id, userId);
                return Ok(voice);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVoice(int id)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { message = "User not authenticated." });

                var deleted = await _voiceService.DeleteVoiceAsync(id, userId);

                if (!deleted)
                    return NotFound(new { message = "Voice record not found." });

                return Ok(new { message = "Voice record deleted successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        
        [HttpGet("audio/{filename}")]
        public IActionResult GetAudioFile(string filename)
        {
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Storage", "Audio", filename);

                if (!System.IO.File.Exists(filePath))
                    return NotFound(new { message = "Audio file not found." });

                var fileBytes = System.IO.File.ReadAllBytes(filePath);
                var extension = Path.GetExtension(filename).ToLower();

                string contentType = extension switch
                {
                    ".mp3" => "audio/mpeg",
                    ".wav" => "audio/wav",
                    ".ogg" => "audio/ogg",
                    ".m4a" => "audio/mp4",
                    ".flac" => "audio/flac",
                    _ => "application/octet-stream"
                };

                return File(fileBytes, contentType);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}