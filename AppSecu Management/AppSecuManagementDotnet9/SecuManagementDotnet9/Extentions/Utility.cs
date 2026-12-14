using Microsoft.IdentityModel.Tokens;
using SecurityManagementDotnet9.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SecurityManagementDotnet9.Extentions
{
    public static class Utility
    {
        public static string GenerateJWTToken(User user,
                                              IConfiguration configuration)
        {
            var issuer =
                configuration["ApplicationSettings:JWT_Issuer"]
                ?? throw new InvalidOperationException("JWT Issuer is not configured.");

            var audience =
                configuration["ApplicationSettings:JWT_Audience"]
                ?? throw new InvalidOperationException("JWT Audience is not configured.");

            var secret =
                configuration["ApplicationSettings:JWT_Secret"]
                ?? throw new InvalidOperationException("JWT Secret is not configured.");

            var expirationMinutes =
                configuration.GetValue<int>("ApplicationSettings:JWT_ExpirationMinutes");

            if (expirationMinutes <= 0)
            {
                throw new InvalidOperationException("JWT Expiration is invalid.");
            }

            var now = DateTime.UtcNow;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),

                new Claim(ClaimTypes.Name, user.Username),

                new Claim(ClaimTypes.Role, user.Role),

                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

            var signingCredentials = new SigningCredentials(signingKey,
                                                            SecurityAlgorithms.HmacSha256);

            var jwtToken = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: now,
                expires: now.AddMinutes(expirationMinutes),
                signingCredentials: signingCredentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(jwtToken);
        }

    }


}
