namespace KnitFlow_Api.Dtos.UserDto
{
    public class ResultUserDto
    {
        public long UserId { get; set; }

        public string UserName { get; set; } = null!;

        public string Role { get; set; } = null!;

        public string FullName { get; set; } = null!;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
