using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CineReserve.Application.Interfaces.Token;
using CineReserve.Domain.Models;
using CineReserve.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Infrastructure.Repositories
{
    public class UserTokenRepositories : IUserTokenRepositories
    {
        private readonly AppDbContext _context;

        public UserTokenRepositories(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
        {
            return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, ct);
        }

        public async Task AddAsync(User user, CancellationToken ct)
        {
            await _context.Users.AddAsync(user, ct);
        }
    }
}
