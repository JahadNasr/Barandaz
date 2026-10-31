namespace Barandaz.Application.DTOs.Auth
{
    public class AuthResponseDto
    {
        public string UserId { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public int ExpiresIn { get; set; }
        public string UserRole { get; set; }
        public bool IsNewUser { get; set; }
    }
}