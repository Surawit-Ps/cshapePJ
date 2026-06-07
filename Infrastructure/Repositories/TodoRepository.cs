namespace capi.Infrastructure.Repositories;

using capi.Application.Contracts;
using capi.Domain.Entities;
using capi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public sealed class TodoRepository : ITodoRepository
{
    private readonly AppDbContext _dbContext;

    public TodoRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<List<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _dbContext.TodoItems.AsNoTracking().OrderBy(item => item.Id).ToListAsync(cancellationToken);

    public Task<TodoItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _dbContext.TodoItems.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

    public async Task<TodoItem> AddAsync(TodoItem todoItem, CancellationToken cancellationToken = default)
    {
        _dbContext.TodoItems.Add(todoItem);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return todoItem;
    }

    public Task UpdateAsync(TodoItem todoItem, CancellationToken cancellationToken = default)
    {
        _dbContext.TodoItems.Update(todoItem);
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(TodoItem todoItem, CancellationToken cancellationToken = default)
    {
        _dbContext.TodoItems.Remove(todoItem);
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
