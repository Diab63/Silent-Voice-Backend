using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Silent_Voice.DTOs.Sign;

namespace Silent_Voice.Services.Interfaces
{
    public interface ISignService
    {
        Task<List<SignResponseDto>> GetUserSignHistoryAsync(string userId);
        Task<SignResponseDto> GetSignByIdAsync(int signId, string userId);
        Task<bool> DeleteSignAsync(int signId, string userId);
        Task<SignResponseDto> SaveSignSentenceAsync(string sentenceEn, string userId);
    }
}