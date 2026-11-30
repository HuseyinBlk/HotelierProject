using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HotelierProject.Business.Abstract;
using HotelierProject.DTO.Concrete.AppUserDtos;
using HotelierProject.Entity.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace HotelierProject.Business.Concrete;

public class JwtTokenManager(IConfiguration configuration, UserManager<AppUser> userManager) : ITokenService
{
    public async Task<TokenResponseDto> CreateTokenAsync(AppUser user)
    {
        var roles = await userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.GivenName, user.Name),
            new(ClaimTypes.Surname, user.Surname),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expireMinutes = double.Parse(configuration["Jwt:ExpireMinutes"] ?? "120");
        var expireDate = DateTime.UtcNow.AddMinutes(expireMinutes);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expireDate,
            Issuer = configuration["Jwt:Issuer"],
            Audience = configuration["Jwt:Audience"],
            SigningCredentials = creds
        };
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return new TokenResponseDto
        {
            Token = tokenHandler.WriteToken(token),
            ExpireDate = expireDate
        };
    }
}