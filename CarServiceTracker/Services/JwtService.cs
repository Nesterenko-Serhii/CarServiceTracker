using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CarServiceTracker.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CarServiceTracker.Services;

public class JwtService(IOptions<JwtOptions> jwtOptions) : IJwtService
{
    private readonly JwtOptions _jwtOptions = jwtOptions.Value;

        public string GenerateJwtToken(Guid userId, string? userName)
        {
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                        new Claim(JwtRegisteredClaimNames.Name, userName),

                    }, "Bearer"),
                    Expires = DateTime.UtcNow.AddMinutes(5),
                    Issuer = _jwtOptions.Issuer,
                    Audience = _jwtOptions.Audience,
                    SigningCredentials = new SigningCredentials
                    (new SymmetricSecurityKey
                            (Encoding.UTF8.GetBytes(_jwtOptions.Key)),
                        SecurityAlgorithms.HmacSha512Signature)
                };
                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);
                return tokenHandler.WriteToken(token);
            }
}