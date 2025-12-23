using Jwt.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Jwt.Service
{
    public class JwtService :IJwtService
    {
        public string generateToken(ApiUserRequest request, JwtSettings jwtSettings)
        {

            if(jwtSettings.Key == null)
            {
                throw new Exception("Key değeri null olamaz");
            }

            else if (request == null)
            {
                throw new Exception("Kullanıcı null gönderilemez");
            }


            else if (request.Username == null || request.Password == null)
            {

                throw new Exception("Kullanıcı adı veya şifre null gönderilemez");
            }

                var user =  Models.ApiUserList.users.FirstOrDefault(x =>
                x.Username == request.Username
                && x.Password == request.Password
                );

            if (user == null)
            {
                throw new Exception("Kullanıcı bulunamadı");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claimList = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, request.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings.Issuer,
                audience: jwtSettings.Audience,
                claims: claimList,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
