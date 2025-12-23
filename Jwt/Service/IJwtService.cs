using Jwt.Models;

namespace Jwt.Service
{
    public interface IJwtService
    {
        public string generateToken(ApiUserRequest request, JwtSettings jwtSettings);

    }
}
