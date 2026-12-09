using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using ToDo.API.Models;

namespace ToDo.API.Service.Jwt
{
    public class JwtService : IJwtService
    {
        public const string TokenIssuer = "ToDo.API";
        private readonly SymmetricSecurityKey _key;

        public JwtService(SymmetricSecurityKey key)
        {
            _key = key;
        }

        public string CreateToken(UserItem user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id_User.ToString())
            };
            var credentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: TokenIssuer,
                audience: TokenIssuer,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
