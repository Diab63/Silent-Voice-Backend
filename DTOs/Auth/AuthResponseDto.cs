namespace Silent_Voice.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string UserID { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Email { get; set; }
        public string Token { get; set; } //JWT Token
        public string Message { get; set; }
    }
}
