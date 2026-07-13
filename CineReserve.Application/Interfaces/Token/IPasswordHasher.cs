

namespace CineReserve.Application.Interfaces.Token
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string hash);
    }
}
