using Jwt.Models;
using Jwt.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Jwt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticateController : ControllerBase
    {
        private readonly JwtSettings _jwtSettings;
        private readonly IJwtService _jwtService;
        public AuthenticateController(IOptions<JwtSettings> jwtSettings, IJwtService jwtService)
        {
            _jwtSettings = jwtSettings.Value;
            _jwtService = jwtService;
        }

        [HttpPost]
        [Route("[action]")]
        public IActionResult Login([FromBody] ApiUserRequest request)
        {
            var token = _jwtService.generateToken(request, _jwtSettings);
            return Ok(token);
        }
    }
}
