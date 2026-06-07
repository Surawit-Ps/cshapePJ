namespace capi.Infrastructure.Repositories;

using capi.Application.Contracts;
using capi.Domain.Entities;
using capi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<List<User>> GetAllUserAsunc(CancellationToken cancellationToken = default) =>
        _dbContext.Users.AsNoTracking().OrderBy(user => user.Id).ToListAsync(cancellationToken);

    public Task<User?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public async Task<User> AddUserAsync(User user, CancellationToken cancellationToken = default)
    {
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return user;
    }

    public Task UpdateUserAsync(User user, CancellationToken cancellationToken = default)
    {
        _dbContext.Users.Update(user);
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteUserAsync(User user, CancellationToken cancellationToken = default)
    {
        _dbContext.Users.Remove(user);
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}   