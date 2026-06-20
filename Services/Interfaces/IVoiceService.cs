using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Silent_Voice.DTOs.Voice;

namespace Silent_Voice.Services.Interfaces
{
    public interface IVoiceService
    {
        Task<VoiceResponseDto> TranscribeAudioAsync(IFormFile audioFile, string language, string userId);
        Task<List<VoiceResponseDto>> GetUserVoiceHistoryAsync(string userId);
        Task<VoiceResponseDto> GetVoiceByIdAsync(int voiceId, string userId);
        Task<bool> DeleteVoiceAsync(int voiceId, string userId);
    }
}