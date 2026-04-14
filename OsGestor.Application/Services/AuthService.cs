using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OsGestor.Application.DTOs;
using OsGestor.Domain.Entities;
using OsGestor.Infrastructure.Data;

namespace OsGestor.Application.Services;

public class AuthService(AppDbContext db, string jwtSecret, string jwtIssuer, string jwtAudience)
{
    public async Task<AuthResponse?> RegisterAsync(RegisterRequest req)
    {
        if (await db.Tenants.AnyAsync(t => t.Email == req.Email))
            return null;

        var tenant = new Tenant
        {
            Name = req.Name,
            Email = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Phone = req.Phone
        };

        db.Tenants.Add(tenant);
        await db.SaveChangesAsync();

        return new AuthResponse(GenerateToken(tenant), tenant.Name, tenant.Email);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest req)
    {
        var tenant = await db.Tenants.FirstOrDefaultAsync(t => t.Email == req.Email && t.Active);
        if (tenant is null || !BCrypt.Net.BCrypt.Verify(req.Password, tenant.PasswordHash))
            return null;

        return new AuthResponse(GenerateToken(tenant), tenant.Name, tenant.Email);
    }

    private string GenerateToken(Tenant tenant)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("tenantId", tenant.Id.ToString()),
            new Claim(ClaimTypes.Email, tenant.Email),
            new Claim(ClaimTypes.Name, tenant.Name)
        };

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(30),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
