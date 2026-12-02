namespace KnitFlow_Api.Dtos.UserDto
{
    public class UpdateUserDto
    {
        public long UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string? NewPassword { get; set; }
        public string Role { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}