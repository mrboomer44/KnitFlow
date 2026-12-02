using KnitFlow_Api.Dtos.AuthDto;
using KnitFlow_Api.Entities;

namespace KnitFlow_Api.Services.AuthServices
{
    public interface IAuthService
    {
        Task<(bool Success,string Message,LoginResponseDto Data)> LoginAsync(LoginDto dto, string ipAddress);
        Task<List<LoginAttempt>> GetBannedIpsAsync();
        Task<(bool Success, string Message)> UnbanAsync(long attemptId);
    }
}
