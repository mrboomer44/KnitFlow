namespace KnitFlow_Api.Dtos.UserDto
{
    public class CreateUserDto
    {
        public string FullName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = "Operatör";
    }
}
