using KnitFlow_Api.Dtos.Common;
using KnitFlow_Api.Dtos.LogDto;

namespace KnitFlow_Api.Services.LogServices
{
    public interface ILogsServices
    {
        Task AddLogAsync(string logType, string message, long? UserId = null, long? orderId = null, long? bagId = null);
        Task<PagedResultDto<ResultLogDto>> GetLogsAsync(string? search, DateTime? startDate, DateTime? endDate,string? logType,int Page = 1,int PageSize = 7);
    }
}
