using AutoMapper;
using BCrypt.Net;
using Dapper;
using KnitFlow_Api.Context;
using KnitFlow_Api.Dtos.UserDto;
using KnitFlow_Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace KnitFlow_Api.Services.UserServices
{
    public class UserService : IUserService
    {
        private readonly KnitFlowContext _context;
        private readonly DepperContext _depperContext;
        private readonly IMapper _mapper;

        public UserService(KnitFlowContext Context, DepperContext depperContext, IMapper mapper)
        {
            _context = Context;
            _depperContext = depperContext;
            _mapper = mapper;
        }

        public async Task<List<ResultUserDto>> GetAllUserAsync(string? search, string? role, bool? isActive)
        {
            var sql = @"SELECT ""UserId"", ""FullName"", ""UserName"", ""Role"", ""IsActive"", ""CreatedAt"" 
                      FROM ""Users""
                      WHERE 1=1";
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += @" AND (""FullName"" ILIKE @Search OR ""UserName"" ILIKE @Search OR ""Role"" ILIKE @Search)";
                parameters.Add("Search", $"%{search.Trim()}%");
            }

            if (!string.IsNullOrWhiteSpace(role))
            {
                sql += @" AND ""Role"" = @Role";
                parameters.Add("Role", role);
            }

            if (isActive.HasValue)
            {
                sql += @" AND ""IsActive"" = @IsActive";
                parameters.Add("IsActive", isActive.Value);
            }

            sql += @" ORDER BY ""UserId"" ASC";

            using var connection = _depperContext.CreateConnection();
            var users = await connection.QueryAsync<ResultUserDto>(sql, parameters);
            return users.ToList();
        }


        public async Task<ResultUserDto?> GetUserByIdAsync(long id)
        {
            var user = await _context.Users.FindAsync(id);
            return user == null ? null : _mapper.Map<ResultUserDto>(user);
        }


        public async Task<(bool Success, string Message)> CreateUserAsync(CreateUserDto dto)
        {
         var exists = await _context.Users.AnyAsync(u => u.UserName == dto.UserName);
            if (exists)
            {
                return (false, "Bu kullanıcı adı zaten kullanılıyor.");
            }
            var user = _mapper.Map<User>(dto);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            user.IsActive = true;
            user.CreatedAt = DateTime.UtcNow;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return (true, "Kullanıcı başarıyla oluşturuldu.");
        }


        public async Task<(bool Success, string Message)> UpdateUserAsync(UpdateUserDto dto)
        {
            var user =await _context.Users.FindAsync(dto.UserId);
            if (user == null)
            {
                return (false, "Kullanıcı bulunamadı.");
            }
            user.FullName = dto.FullName;
            user.UserName = dto.UserName;
            user.Role = dto.Role;
            user.IsActive = dto.IsActive;
            if(!string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            }
            await _context.SaveChangesAsync();
            return (true, "Kullanıcı güncellendi.");
        }


        public async Task<bool> ToggleUserStatusAsync(long id)
        {
            var user = await _context.Users.FindAsync(id);
            if(user == null) return false;

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task<(bool Success, string Message)> DeleteUserAsync(long id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return (false, "Kullanıcı bulunamadı.");

            var hasRecords = await _context.Orders.AnyAsync(o=>o.CreatedBy == id)
                          || await _context.Bags.AnyAsync(b=> b.CompletedBy == id)
                          || await _context.BagComponents.AnyAsync(bc=> bc.OperatorId == id)
                          || await _context.Logs.AnyAsync(l=>l.UserId == id);

            if (hasRecords)
            {
                return (false, "Bu kullanıcının geçmiş işlem kayıtları bulunduğu için silinemez. Bunun yerine pasif yapabilirsiniz.");
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return (true, "Kullanıcı silindi.");
        } 
    }
}