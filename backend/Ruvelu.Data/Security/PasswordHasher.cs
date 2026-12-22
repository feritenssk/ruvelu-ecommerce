using Ruvelu.Core.Interfaces;

namespace Ruvelu.Data.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        private readonly string _dummyHash;
        public PasswordHasher()
        {
            _dummyHash = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString());
        }
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
        public bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        public void VerifyAgainstDummyHash(string password)
        {
            BCrypt.Net.BCrypt.Verify(password, _dummyHash);
        }

    }
}