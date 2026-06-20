using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Silent_Voice.Data;
using Silent_Voice.DTOs.Voice;
using Silent_Voice.Models;
using Silent_Voice.Services.Interfaces;
using Silent_Voice.Helpers;

namespace Silent_Voice.Services.Implementations
{
    public class VoiceService : IVoiceService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ITranslationService _translationService;
        private readonly string _audioStoragePath;

        public VoiceService(
            ApplicationDbContext context,
            IConfiguration configuration,
            ITranslationService translationService)
        {
            _context = context;
            _configuration = configuration;
            _translationService = translationService;

            _audioStoragePath = Path.Combine(Directory.GetCurrentDirectory(), "Storage", "Audio");
            Directory.CreateDirectory(_audioStoragePath);
        }

        public async Task<VoiceResponseDto> TranscribeAudioAsync(IFormFile audioFile, string language, string userId)
        {
            if (audioFile == null || audioFile.Length == 0)
                throw new Exception("Audio file is empty or invalid.");

            var allowedExtensions = new[] { ".wav", ".mp3", ".ogg", ".m4a", ".flac" };
            var fileExtension = Path.GetExtension(audioFile.FileName).ToLower();

            if (!allowedExtensions.Contains(fileExtension))
                throw new Exception($"Invalid file type. Allowed: {string.Join(", ", allowedExtensions)}");

            if (audioFile.Length > 25 * 1024 * 1024)
                throw new Exception("File size exceeds 25MB limit.");

            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(_audioStoragePath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await audioFile.CopyToAsync(stream);
            }

            try
            {
                Console.WriteLine($"==== STARTING TRANSCRIPTION ====");
                Console.WriteLine($"File: {fileName}");
                Console.WriteLine($"Language: {language}");

                var transcribedText = await TranscribeFullAudioAsync(filePath, language);

                Console.WriteLine($"==== TRANSCRIPTION COMPLETE ====");
                Console.WriteLine($"Result: {transcribedText}");
                Console.WriteLine($"Length: {transcribedText.Length} characters");

                string englishText;
                string arabicText;

                if (language == "en")
                {
                    englishText = transcribedText;
                    Console.WriteLine($"Translating EN → AR...");
                    arabicText = await _translationService.TranslateToArabicAsync(transcribedText);
                    Console.WriteLine($"Arabic translation: {arabicText}");
                }
                else
                {
                    arabicText = transcribedText;
                    Console.WriteLine($"Translating AR → EN...");
                    englishText = await _translationService.TranslateToEnglishAsync(transcribedText);
                    Console.WriteLine($"English translation: {englishText}");
                }

                var voiceRecord = new VoiceTxt
                {
                    VoiceEn = fileName,
                    TranscriptedtextEn = englishText,
                    TranscriptedtextAr = arabicText,
                    Date = DateTime.UtcNow,
                    UserID = userId
                };

                _context.VoiceTexts.Add(voiceRecord);
                await _context.SaveChangesAsync();

                return new VoiceResponseDto
                {
                    VoiceID = voiceRecord.VoiceID,
                    TranscriptedTextEn = voiceRecord.TranscriptedtextEn,
                    TranscriptedTextAr = voiceRecord.TranscriptedtextAr,
                    AudioUrl = $"/api/voice/audio/{fileName}",
                    Language = language,
                    Date = voiceRecord.Date,
                    Message = "Audio transcribed and translated successfully!"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
                if (File.Exists(filePath))
                    File.Delete(filePath);

                throw new Exception($"Processing failed: {ex.Message}");
            }
        }

        
        private async Task<string> TranscribeFullAudioAsync(string audioFilePath, string language)
        {
            var speechKey = _configuration["Azure:SpeechKey"]
                    ?.NullIfEmpty()
                    ?? "";
            var speechRegion = "switzerlandnorth";

            if (string.IsNullOrEmpty(speechKey) || string.IsNullOrEmpty(speechRegion))
                throw new Exception("Azure Speech credentials not configured");

            var speechConfig = SpeechConfig.FromSubscription(speechKey, speechRegion);
            speechConfig.SpeechRecognitionLanguage = language == "ar" ? "ar-EG" : "en-US";

            Console.WriteLine($"[CONFIG] Using language: {speechConfig.SpeechRecognitionLanguage}");
            Console.WriteLine($"[CONFIG] Audio file: {audioFilePath}");

            var fullTranscription = new StringBuilder();

            var stopRecognition = new TaskCompletionSource<int>();

            int phraseCount = 0;

            using var audioConfig = AudioConfig.FromWavFileInput(audioFilePath);
            using var recognizer = new SpeechRecognizer(speechConfig, audioConfig);

            recognizer.Recognizing += (s, e) =>
            {
                Console.WriteLine($"[RECOGNIZING...] {e.Result.Text}");
            };

            recognizer.Recognized += (s, e) =>
            {
                if (e.Result.Reason == ResultReason.RecognizedSpeech)
                {
                    phraseCount++;
                    Console.WriteLine($"[RECOGNIZED #{phraseCount}] {e.Result.Text}");

                    fullTranscription.Append(e.Result.Text);
                    fullTranscription.Append(" ");
                }
                else if (e.Result.Reason == ResultReason.NoMatch)
                {
                    Console.WriteLine($"[NO MATCH] Speech could not be recognized");
                }
            };

            recognizer.Canceled += (s, e) =>
            {
                Console.WriteLine($"[CANCELED] Reason: {e.Reason}");

                if (e.Reason == CancellationReason.Error)
                {
                    Console.WriteLine($"[ERROR] Code: {e.ErrorCode}");
                    Console.WriteLine($"[ERROR] Details: {e.ErrorDetails}");
                }
                stopRecognition.TrySetResult(0);
            };

            recognizer.SessionStopped += (s, e) =>
            {
                Console.WriteLine($"[SESSION STOPPED] Audio finished");
                stopRecognition.TrySetResult(0);
            };

            Console.WriteLine($"[START] Starting continuous recognition...");

            await recognizer.StartContinuousRecognitionAsync();

            Console.WriteLine($"[WAITING] Waiting for audio to complete...");

            await stopRecognition.Task;

            Console.WriteLine($"[STOPPING] Stopping recognition...");

            await recognizer.StopContinuousRecognitionAsync();

            var result = fullTranscription.ToString().Trim();

            Console.WriteLine($"[RESULT] Total phrases: {phraseCount}");
            Console.WriteLine($"[RESULT] Full text: {result}");
            Console.WriteLine($"[RESULT] Length: {result.Length} characters");

            if (string.IsNullOrEmpty(result))
                throw new Exception("No speech could be recognized from the audio.");

            return result;
        }

        public async Task<List<VoiceResponseDto>> GetUserVoiceHistoryAsync(string userId)
        {
            var voices = await _context.VoiceTexts
                .Where(v => v.UserID == userId)
                .OrderByDescending(v => v.Date)
                .Select(v => new VoiceResponseDto
                {
                    VoiceID = v.VoiceID,
                    TranscriptedTextEn = v.TranscriptedtextEn,
                    TranscriptedTextAr = v.TranscriptedtextAr,
                    AudioUrl = $"/api/voice/audio/{v.VoiceEn}",
                    Language = !string.IsNullOrEmpty(v.TranscriptedtextEn) ? "en" : "ar",
                    Date = v.Date,
                    Message = string.Empty
                })
                .ToListAsync();

            return voices;
        }

        public async Task<VoiceResponseDto> GetVoiceByIdAsync(int voiceId, string userId)
        {
            var voice = await _context.VoiceTexts
                .Where(v => v.VoiceID == voiceId && v.UserID == userId)
                .FirstOrDefaultAsync();

            if (voice == null)
                throw new Exception("Voice record not found.");

            return new VoiceResponseDto
            {
                VoiceID = voice.VoiceID,
                TranscriptedTextEn = voice.TranscriptedtextEn,
                TranscriptedTextAr = voice.TranscriptedtextAr,
                AudioUrl = $"/api/voice/audio/{voice.VoiceEn}",
                Language = !string.IsNullOrEmpty(voice.TranscriptedtextEn) ? "en" : "ar",
                Date = voice.Date,
                Message = string.Empty
            };
        }

        public async Task<bool> DeleteVoiceAsync(int voiceId, string userId)
        {
            var voice = await _context.VoiceTexts
                .Where(v => v.VoiceID == voiceId && v.UserID == userId)
                .FirstOrDefaultAsync();

            if (voice == null)
                return false;

            var filePath = Path.Combine(_audioStoragePath, voice.VoiceEn);
            if (File.Exists(filePath))
                File.Delete(filePath);

            _context.VoiceTexts.Remove(voice);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}