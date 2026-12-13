using Microsoft.AspNetCore.Mvc;
using Ruvelu.API.Dtos.Auth;
using Ruvelu.API.Mappings;
using Ruvelu.Core.Interfaces;

namespace Ruvelu.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public AuthController(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var email = UserMappings.NormalizeEmail(dto.Email);
            var username = UserMappings.NormalizeUsername(dto.Username);

            if (await _userRepository.EmailExistsAsync(email))
            {
                return Problem(detail: "Bu e-posta adresi zaten kayıtlı.", statusCode: StatusCodes.Status409Conflict);
            }

            if (await _userRepository.UsernameExistsAsync(username))
            {
                return Problem(detail: "Bu kullanıcı adı zaten alınmış.", statusCode: StatusCodes.Status409Conflict);
            }

            var passwordHash = _passwordHasher.HashPassword(dto.Password);
            var user = dto.ToEntity(passwordHash);
            await _userRepository.AddAsync(user);

            return StatusCode(StatusCodes.Status201Created, user.ToResponseDto());
        }
    }
}
