using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Silent_Voice.Data;
using Silent_Voice.DTOs.Sign;
using Silent_Voice.Models;
using Silent_Voice.Services.Interfaces;

namespace Silent_Voice.Services.Implementations
{
    public class SignService : ISignService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITranslationService _translationService;
        private readonly IHttpClientFactory _httpClientFactory;

        public SignService(
            ApplicationDbContext context,
            ITranslationService translationService,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _context = context;
            _translationService = translationService;
            _httpClientFactory = httpClientFactory;

        }

        public async Task<List<SignResponseDto>> GetUserSignHistoryAsync(string userId)
        {
            var signs = await _context.SignTexts
                .Where(s => s.UserID == userId)
                .OrderByDescending(s => s.Date)
                .Select(s => new SignResponseDto
                {
                    SignID = s.SignID,
                    TranscriptedTextEn = s.TranscriptedtextEn,
                    TranscriptedTextAr = s.TranscriptedtextAr,
                    Date = s.Date,
                    Message = string.Empty
                })
                .ToListAsync();

            return signs;
        }

        
        public async Task<SignResponseDto> GetSignByIdAsync(int signId, string userId)
        {
            var sign = await _context.SignTexts
                .Where(s => s.SignID == signId && s.UserID == userId)
                .FirstOrDefaultAsync();

            if (sign == null)
                throw new Exception("Sign record not found.");

            return new SignResponseDto
            {
                SignID = sign.SignID,
                TranscriptedTextEn = sign.TranscriptedtextEn,
                TranscriptedTextAr = sign.TranscriptedtextAr,
                Date = sign.Date,
                Message = string.Empty
            };
        }

      
        public async Task<bool> DeleteSignAsync(int signId, string userId)
        {
            var sign = await _context.SignTexts
                .Where(s => s.SignID == signId && s.UserID == userId)
                .FirstOrDefaultAsync();

            if (sign == null)
                return false;

            

            _context.SignTexts.Remove(sign);
            await _context.SaveChangesAsync();

            return true;
        }

        
        public async Task<SignResponseDto> SaveSignSentenceAsync(string sentenceEn, string userId)
        {
            if (string.IsNullOrWhiteSpace(sentenceEn))
                throw new Exception("Sentence cannot be empty.");

            var arabicText = await _translationService.TranslateToArabicAsync(sentenceEn);

            var signRecord = new SignTxt
            {
                TranscriptedtextEn = sentenceEn.Trim(),
                TranscriptedtextAr = arabicText,
                Date = DateTime.UtcNow,
                UserID = userId
            };

            _context.SignTexts.Add(signRecord);
            await _context.SaveChangesAsync();

            return new SignResponseDto
            {
                SignID = signRecord.SignID,
                TranscriptedTextEn = signRecord.TranscriptedtextEn,
                TranscriptedTextAr = signRecord.TranscriptedtextAr,
                Date = signRecord.Date,
                Message = "Sign sentence saved successfully!"
            };
        }
    }
}