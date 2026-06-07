namespace capi.Application.Services;

using capi.Application.Contracts;
using capi.Domain.Entities;

public sealed class UserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository) => _repository = repository;

    public Task<List<User>> GetAllUserAsunc(CancellationToken cancellationToken = default) =>
        _repository.GetAllUserAsunc(cancellationToken);

    public Task<User?> GetUserByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _repository.GetUserByIdAsync(id, cancellationToken);

    public async Task<User> AddUserAsync(User user, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(user.Username))
        {
            throw new ArgumentException("Username is required.", nameof(user.Username));
        }

        if (string.IsNullOrWhiteSpace(user.Email))
        {
            throw new ArgumentException("Email is required.", nameof(user.Email));
        }

        if (string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            throw new ArgumentException("PasswordHash is required.", nameof(user.PasswordHash));
        }

        return await _repository.AddUserAsync(user, cancellationToken);
    }

    public Task UpdateUserAsync(User user, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(user.Username))
        {
            throw new ArgumentException("Username is required.", nameof(user.Username));
        }

        if (string.IsNullOrWhiteSpace(user.Email))
        {
            throw new ArgumentException("Email is required.", nameof(user.Email));
        }

        if (string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            throw new ArgumentException("PasswordHash is required.", nameof(user.PasswordHash));
        }

        return _repository.UpdateUserAsync(user, cancellationToken);
    }

    public Task DeleteUserAsync(User user, CancellationToken cancellationToken = default) =>
        _repository.DeleteUserAsync(user, cancellationToken);
}