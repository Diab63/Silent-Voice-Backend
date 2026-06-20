namespace Silent_Voice.Models
{
    public class AppUser
    {
        // Primary Key
        public string UserID { get; set; } = Guid.NewGuid().ToString();

        // Basic Info
        public string FName { get; set; }
        public string LName { get; set; }
        public string Email { get; set; }

        // Email Verification
        public bool IsEmailConfirmed { get; set; } = false;
        public string? EmailConfirmationOtp { get; set; } // OTP for email verification
        public DateTime? EmailOtpExpiry { get; set; } // When the OTP expires
        public DateTime? EmailConfirmationOtpLastSent { get; set; } // Last sent time
        public int EmailConfirmationOtpAttempts { get; set; } = 0; // Attempt counter

        // Password Reset
        public string? PasswordResetOtp { get; set; } // OTP for password reset
        public DateTime? PasswordResetOtpExpiry { get; set; } // When the reset OTP expires
        public DateTime? PasswordResetOtpLastSent { get; set; } // Last sent time
        public int PasswordResetOtpAttempts { get; set; } = 0; // Attempt counter
        public bool IsPasswordResetOtpVerified { get; set; } = false;

        // Account Status
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }

        // Password
        public string Password { get; set; }
        public string ConPassword { get; set; } // Confirm Password - only for registration validation, not stored

        public string? GoogleId { get; set; }
        public bool IsGoogleAccount { get; set; } = false;

        // Navigation Properties
        public ICollection<SignTxt> SignTexts { get; set; }
        public ICollection<VoiceTxt> VoiceTexts { get; set; }
    }
}
