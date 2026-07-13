

using CineReserve.Domain.Models;

namespace CineReserve.Application.Interfaces.Token
{
    public interface IUserTokenRepositories
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken ct);
        Task AddAsync(User user, CancellationToken ct);
    }
}
