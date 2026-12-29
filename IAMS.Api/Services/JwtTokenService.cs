using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IAMS.Api.DTOs;
using IAMS.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace IAMS.Api.Services;

public class JwtTokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public AuthResponseDto CreateResponse(User user, int? studentId, int? teacherId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        if (studentId.HasValue)
        {
            claims.Add(new Claim("StudentId", studentId.Value.ToString()));
        }

        if (teacherId.HasValue)
        {
            claims.Add(new Claim("TeacherId", teacherId.Value.ToString()));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var minutes = double.Parse(_configuration["Jwt:ExpiresInMinutes"] ?? "120");
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutes),
            signingCredentials: credentials);

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }
}
