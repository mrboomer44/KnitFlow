using Dapper;
using KnitFlow_Api.Context;
using KnitFlow_Api.Dtos.Common;
using KnitFlow_Api.Dtos.LogDto;
using KnitFlow_Api.Entities;

namespace KnitFlow_Api.Services.LogServices
{
    public class LogServices : ILogsServices
    {
        private readonly KnitFlowContext _context;
        private readonly DepperContext _depperContext;

        public LogServices(KnitFlowContext context, DepperContext depperContext)
        {
            _context = context;
            _depperContext = depperContext;
        }

        public async Task AddLogAsync(string logType, string message, long? UserId = null, long? orderId = null, long? bagId = null)
        {
            var log = new Log
            {
                LogType = logType,
                Message = message,
                UserId = UserId,
                OrderId = orderId,
                BagId = bagId,
                CreatedAt = DateTime.UtcNow
            };
            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<PagedResultDto<ResultLogDto>> GetLogsAsync(string? search, DateTime? startDate, DateTime? endDate, string? logType, int Page = 1, int PageSize = 7)
        {
            if(Page < 0) Page = 1;
            if(PageSize < 0) PageSize = 7;

            var whereSql = "WHERE 1=1";
            var parameters = new DynamicParameters();


            if(!string.IsNullOrEmpty(search))
            {
                whereSql += @" AND (l.""Message"" ILIKE @Search OR u.""FullName"" ILIKE @Search)";
                parameters.Add("Search", $"%{search.Trim()}%");
            }

            if(startDate.HasValue)
            {
                whereSql += @" AND l.""CreatedAt"" >= @StartDate";
                parameters.Add("StartDate", DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc));
            }

            if(endDate.HasValue)
            {
                whereSql += @" AND l.""CreatedAt"" < @EndDate";
                parameters.Add("EndDate", DateTime.SpecifyKind(endDate.Value.Date.AddDays(1), DateTimeKind.Utc));
            }

            if(!string.IsNullOrEmpty(logType) && logType != "Tümü")
            {
                whereSql += @" AND l.""LogType"" = @LogType";
                parameters.Add("LogType", logType);
            }

            var fromSql = @"FROM ""Logs"" l LEFT JOIN ""Users"" u ON u.""UserId"" = l.""UserId""";
            var countSql = $"SELECT COUNT(*)" + fromSql + whereSql;

            var dataSql = @"SELECT l.""LogID"" AS ""LogId"", COALESCE(u.""FullName"", 'Sistem') AS ""UserFullName"", l.""LogType"", l.""Message"", l.""OrderId"", l.""BagId"", l.""CreatedAt""" + fromSql + whereSql + @" ORDER BY l.""CreatedAt"" DESC LIMIT @PageSize OFFSET @Offset";


            parameters.Add("PageSize", PageSize);
            parameters.Add("Offset", (Page - 1) * PageSize);


            using var connection = _depperContext.CreateConnection();
            var totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);
            var items = await connection.QueryAsync<ResultLogDto>(dataSql, parameters);

            return new PagedResultDto<ResultLogDto>
            {
                Items = items.ToList(),
                TotalCount = totalCount,
                Page = Page,
                PageSize = PageSize
            };

        }
    }
}
