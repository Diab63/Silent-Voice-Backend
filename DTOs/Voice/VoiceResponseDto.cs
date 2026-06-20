namespace Silent_Voice.DTOs.Voice
{
    public class VoiceResponseDto
    {
        public int VoiceID { get; set; }
        public string TranscriptedTextEn { get; set; }
        public string TranscriptedTextAr { get; set; }
        public string? AudioUrl { get; set; } 
        public string Language { get; set; } // "en" or "ar"
        public DateTime Date { get; set; }
        public string Message { get; set; }
    }
}