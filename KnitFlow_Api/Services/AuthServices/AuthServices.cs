using DotNetEnv;
using KnitFlow_Api.Context;
using KnitFlow_Api.Dtos.AuthDto;
using KnitFlow_Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using KnitFlow_Api.Services.LogServices;

namespace KnitFlow_Api.Services.AuthServices
{
    public class AuthServices : IAuthService
    {
        private readonly KnitFlowContext _context;
        private readonly ILogsServices _logService;

        public AuthServices(KnitFlowContext context, ILogsServices logsServices)
        {
            _context = context;
            _logService = logsServices;
        }
        public async Task<(bool Success, string Message, LoginResponseDto Data)> LoginAsync(LoginDto dto, string ipAddress)
        {
            var now = DateTime.UtcNow;


            var attempt = await _context.LoginAttempts.FirstOrDefaultAsync(x => x.IpAddress == ipAddress);

            if (attempt != null && attempt.BannedUntil > now)
            {
                var acilisZamani = attempt.BannedUntil.Value.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
                var kalan = attempt.BannedUntil.Value - now;
                return (false, $"Çok fazla hatalı giriş yaptınız. Engeliniz {acilisZamani} tarihinde açılacak ({(int)kalan.TotalHours} saat {kalan.Minutes} dk kaldı).", null);
            }


            if (attempt != null && attempt.BannedUntil <= now)
            {
                attempt.FailedCount = 0;
                attempt.BannedUntil = null;
            }


            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == dto.UserName);
            var sifreDogruMu = user != null && BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);


            if (!sifreDogruMu)
            {
                if (attempt == null)
                {
                    attempt = new LoginAttempt
                    {
                        IpAddress = ipAddress,
                        FailedCount = 1,
                        LastUserName = dto.UserName,
                        LastAttemptAt = now
                    };
                    _context.LoginAttempts.Add(attempt);
                }
                else
                {
                    attempt.FailedCount += 1;
                    attempt.LastUserName = dto.UserName;
                    attempt.LastAttemptAt = now;
                }

                if (attempt.FailedCount >= 3)
                {
                    attempt.BannedUntil = now.AddHours(24);
                    await _context.SaveChangesAsync();

                    await _logService.AddLogAsync("Danger", $"{ipAddress} IP adresi 3 hatalı giriş nedeniyle 24 saat engellendi (Denenen: {dto.UserName}).");

                    var acilisZamani = attempt.BannedUntil.Value.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
                    return (false, $"3 kez hatalı giriş yaptınız. Engeliniz {acilisZamani} tarihine kadar (24 saat) sürecektir.", null);
                }

                await _context.SaveChangesAsync();
                return (false, $"Kullanıcı adı veya şifre hatalı. Kalan hak: {3 - attempt.FailedCount}", null);
            }


            if (!user!.IsActive)
                return (false, "Hesabınız pasif durumdadır.", null);

 
            if (attempt != null)
            {
                attempt.FailedCount = 0;
                attempt.BannedUntil = null;
                await _context.SaveChangesAsync();
            }

            var expiresAt = dto.RememberMe ? now.AddDays(7) : now.AddHours(12);
            var token = CreateToken(user, expiresAt);

            await _logService.AddLogAsync("Info", $"{user.FullName} sisteme giriş yaptı ({ipAddress}).", user.UserId);

            return (true, "Giriş başarılı.", new LoginResponseDto
            {
                Token = token,
                UserId = user.UserId,
                FullName = user.FullName,
                Role = user.Role,
                ExpiresAt = expiresAt
            });
        }

        public async Task<List<LoginAttempt>> GetBannedIpsAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.LoginAttempts
                .Where(x => x.BannedUntil != null && x.BannedUntil > now).OrderByDescending(x => x.LastAttemptAt)
                .ToListAsync();
        }

        public async Task<(bool Success, string Message)> UnbanAsync(long attemptId)
        {
            var attempt = await _context.LoginAttempts.FindAsync(attemptId);
            if (attempt == null)
                return (false, "Kayıt bulunamadı.");
            attempt.BannedUntil = null;
            attempt.FailedCount = 0;
            await _context.SaveChangesAsync();
            return (true, "IP engeli kaldırıldı.");
        }

        private string CreateToken(User user, DateTime expiresAt)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Env.GetString("JWT_KEY")!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: Env.GetString("JWT_ISSUER"),
                audience: Env.GetString("JWT_AUDIENCE"),
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
