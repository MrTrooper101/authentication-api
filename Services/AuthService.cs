using authentication_api.Data;
using authentication_api.DTOs;
using authentication_api.Models;
using Microsoft.EntityFrameworkCore;

namespace authentication_api.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        private readonly TokenService _tokenService;

        public AuthService(AppDbContext db, TokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        public async Task Register(RegisterDto dto)
        {
            if (await _db.Users.AnyAsync(x => x.Email == dto.Email))
                throw new Exception("Email already exists");

            var user = new User
            {
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        public async Task<AuthResponseDto> Login(LoginDto dto)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            var access = _tokenService.CreateAccessToken(user);
            var refresh = _tokenService.CreateRefreshToken();

            user.RefreshToken = refresh;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            await _db.SaveChangesAsync();

            return new AuthResponseDto(access, refresh);
        }

        public async Task<AuthResponseDto> Refresh(string refreshToken)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);

            if (user == null ||
                user.RefreshTokenExpiry < DateTime.UtcNow)
                throw new Exception("Invalid refresh token");

            var newAccess = _tokenService.CreateAccessToken(user);
            var newRefresh = _tokenService.CreateRefreshToken();

            user.RefreshToken = newRefresh;

            await _db.SaveChangesAsync();

            return new AuthResponseDto(newAccess, newRefresh);
        }
    }
}