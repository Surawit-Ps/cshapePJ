namespace capi.Application.Services;

using capi.Application.Contracts;
using capi.Domain.Entities;

public sealed class TodoService
{
    private readonly ITodoRepository _repository;

    public TodoService(ITodoRepository repository) => _repository = repository;

    public Task<List<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _repository.GetAllAsync(cancellationToken);

    public Task<TodoItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _repository.GetByIdAsync(id, cancellationToken);

    public async Task<TodoItem> CreateAsync(TodoItem todoItem, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(todoItem.Title))
        {
            throw new ArgumentException("Title is required.", nameof(todoItem.Title));
        }

        return await _repository.AddAsync(todoItem, cancellationToken);
    }

    public Task UpdateAsync(TodoItem todoItem, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(todoItem.Title))
        {
            throw new ArgumentException("Title is required.", nameof(todoItem.Title));
        }

        return _repository.UpdateAsync(todoItem, cancellationToken);
    }

    public Task DeleteAsync(TodoItem todoItem, CancellationToken cancellationToken = default) =>
        _repository.DeleteAsync(todoItem, cancellationToken);
}
