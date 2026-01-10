using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Theta.Application.Common.Interfaces;
using Theta.Application.DTOs.Auth;
using Theta.Domain.Entities;
using Theta.Infrastructure.Persistence;

namespace Theta.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;

    public AuthService(UserManager<ApplicationUser> userManager, IConfiguration configuration, ApplicationDbContext context)
    {
        _userManager = userManager;
        _configuration = configuration;
        _context = context;
    }

    public async Task<AuthResponse> LoginAsync(LoginDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            throw new Exception("Invalid credentials");
        if (user.IsBanned)
            throw new Exception("Account is banned");

        var result = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!result)
            throw new Exception("Invalid credentials");

        var token = GenerateJwtToken(user);
        var refreshToken = await IssueRefreshToken(user);

        return new AuthResponse(user.Id, user.Email!, user.FullName, token, refreshToken);
    }

    public async Task<AuthResponse> RegisterAsync(RegisterDto request)
    {
        var userExists = await _userManager.FindByEmailAsync(request.Email);
        if (userExists != null)
            throw new Exception("User already exists");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            IsVerified = false,
            TrustScore = 50.0m
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Registration failed: {errors}");
        }

        var token = GenerateJwtToken(user);
        var refreshToken = await IssueRefreshToken(user);
        return new AuthResponse(user.Id, user.Email!, user.FullName, token, refreshToken);
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken)
    {
        var tokenRecord = await _context.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == refreshToken);

        if (tokenRecord == null || !tokenRecord.IsActive)
            throw new Exception("Invalid refresh token");

        if (tokenRecord.User.IsBanned)
            throw new Exception("Account is banned");

        tokenRecord.RevokedAt = DateTime.UtcNow;
        var newJwt = GenerateJwtToken(tokenRecord.User);
        var newRefresh = await IssueRefreshToken(tokenRecord.User);
        await _context.SaveChangesAsync();

        return new AuthResponse(tokenRecord.User.Id, tokenRecord.User.Email!, tokenRecord.User.FullName, newJwt, newRefresh);
    }

    private string GenerateJwtToken(ApplicationUser user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["Secret"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];

        if (string.IsNullOrEmpty(secretKey))
            throw new Exception("JWT Secret is missing in configuration.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("FullName", user.FullName)
        };

        var roles = _userManager.GetRolesAsync(user).GetAwaiter().GetResult();
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private async Task<string> IssueRefreshToken(ApplicationUser user)
    {
        var token = GenerateRefreshToken();
        _context.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(14)
        });
        await _context.SaveChangesAsync();
        return token;
    }

    private static string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }
}
