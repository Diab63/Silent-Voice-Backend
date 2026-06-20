using System.Threading.Tasks;

namespace Silent_Voice.Services.Interfaces
{
    public interface ITranslationService
    {
        Task<string> TranslateToArabicAsync(string englishText);
        Task<string> TranslateToEnglishAsync(string arabicText);
    }
}