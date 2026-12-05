
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BizERP.Application.DTOs;
using BizERP.Application.Interfaces;
using BizERP.Application.Services;
using BizERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BizERP.Infrastructure.Authentication;

public class JwtService(
    BizErpDbContext db,
    IConfiguration config) : IAuthService
{
    public async Task<LoginResponse?> LoginAsync(
        LoginRequest r,
        CancellationToken ct)
    {
        var u = await db.Users
            .Include(x => x.Role)
            .SingleOrDefaultAsync(
                x => x.Email == r.Email && x.IsActive,
                ct);

        if (u is null || !PasswordHasher.Verify(r.Password, u.PasswordHash))
            return null;

        var sec = config["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT key missing");

        var creds = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(sec)),
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Email, u.Email),
            new Claim(ClaimTypes.Role, u.Role.Name),
            new Claim(ClaimTypes.Name, $"{u.FirstName} {u.LastName}")
        };

        var token = new JwtSecurityToken(
            config["Jwt:Issuer"],
            config["Jwt:Audience"],
            claims,
            expires: DateTime.UtcNow.AddMinutes(
                double.Parse(config["Jwt:ExpirationMinutes"] ?? "60")),
            signingCredentials: creds);

        return new LoginResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            u.Id,
            $"{u.FirstName} {u.LastName}",
            u.Role.Name);
    }

    public async Task<CurrentUserDto?> MeAsync(
        int id,
        CancellationToken ct)
    {
        var u = await db.Users
            .Include(x => x.Role)
            .SingleOrDefaultAsync(x => x.Id == id, ct);

        return u is null
            ? null
            : new(
                u.Id,
                $"{u.FirstName} {u.LastName}",
                u.Email,
                u.Role.Name);
    }
}
