using Ruvelu.API.Dtos.Auth;
using Ruvelu.Core.Entities;

namespace Ruvelu.API.Mappings
{
    public static class UserMappings
    {
        public static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        public static string NormalizeUsername(string username)
        {
            return username.Trim().ToLowerInvariant();
        }

        public static User ToEntity(this RegisterDto dto, string passwordHash)
        {
            return new User
            {
                Username = NormalizeUsername(dto.Username),
                Email = NormalizeEmail(dto.Email),
                PasswordHash = passwordHash
            };
        }

        public static UserResponseDto ToResponseDto(this User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email
            };
        }
    }
}
