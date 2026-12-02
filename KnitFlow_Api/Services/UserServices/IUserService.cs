using KnitFlow_Api.Dtos.UserDto;

namespace KnitFlow_Api.Services.UserServices
{
    public interface IUserService
    {
        Task<List<ResultUserDto>> GetAllUserAsync(string? search, string? role, bool? isActive);
        Task<ResultUserDto?> GetUserByIdAsync(long id);
        Task<(bool Success, string Message)> CreateUserAsync(CreateUserDto dto);
        Task<(bool Success, string Message)> UpdateUserAsync(UpdateUserDto dto);
        Task<bool> ToggleUserStatusAsync(long id);
        Task<(bool Success, string Message)> DeleteUserAsync(long id);
    }
}
