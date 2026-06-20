namespace Silent_Voice.Models
{
    public class SignTxt
    {
        // Primary Key
        public int SignID { get; set; }

        // The sign language video file path or URL
        //public string Signimg { get; set; }

        // AI-transcribed text results
        public string TranscriptedtextEn { get; set; } // Transcripted text in English
        public string TranscriptedtextAr { get; set; } // Transcripted text in Arabic

        // When this record was created
        public DateTime Date { get; set; }

        // Foreign Key → User
        public string UserID { get; set; }

        // Navigation Property (to access the User object)
        public AppUser User { get; set; }
    }
}
