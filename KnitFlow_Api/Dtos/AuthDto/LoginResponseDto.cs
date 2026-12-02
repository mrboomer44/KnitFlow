namespace KnitFlow_Api.Dtos.AuthDto
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = null!;
        public long UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Role { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
    }
}
