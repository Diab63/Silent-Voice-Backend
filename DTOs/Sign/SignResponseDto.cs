namespace Silent_Voice.DTOs.Sign
{
    public class SignResponseDto
    {
            public int SignID { get; set; }
            public string TranscriptedTextEn { get; set; }
            public string TranscriptedTextAr { get; set; }
            public DateTime Date { get; set; }
            public string Message { get; set; } = string.Empty;
    }
}
