

using CineReserve.Domain.Models;

namespace CineReserve.Application.Interfaces.Token
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
