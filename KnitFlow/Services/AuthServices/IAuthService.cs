using KnitFlow.Dtos.AuthDto;
using KnitFlow.Entities;

namespace KnitFlow.Services.AuthServices
{
    public interface IAuthService
    {
        Task<(bool Success,string Message,LoginResponseDto Data)> LoginAsync(LoginDto dto, string ipAddress);
        Task<List<LoginAttempt>> GetBannedIpsAsync();
        Task<(bool Success, string Message)> UnbanAsync(long attemptId);
    }
}
