using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Silent_Voice.DTOs.Voice
{
    public class VoiceUploadDto
    {
        [Required(ErrorMessage = "Audio file is required")]
        public IFormFile? AudioFile { get; set; }

        [Required(ErrorMessage = "Language is required")]
        [RegularExpression("^(en|ar)$", ErrorMessage = "Language must be 'en' for English or 'ar' for Arabic")]
        public string Language { get; set; } 
    }
}