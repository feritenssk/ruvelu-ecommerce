using Ruvelu.API.Dtos.Auth;
using Ruvelu.Core.Entities;

namespace Ruvelu.API.Mappings
{
    public static class UserMappings
    {
        public static User ToEntity(this RegisterDto dto, string passwordHash)
        {
            return new User
            {
                Username = dto.Username.Trim().ToLowerInvariant(),
                Email = dto.Email.Trim().ToLowerInvariant(),
                PasswordHash = passwordHash
            };
        }
    }
}
