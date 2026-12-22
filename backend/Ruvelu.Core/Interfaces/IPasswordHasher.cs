namespace Ruvelu.Core.Interfaces
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
        void VerifyAgainstDummyHash(string password);
    }
}