using Application.Abstractions;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Infrastructure.InMemory;

public sealed class InMemoryTodoRepository(ILoggerFactory _loggerFactory) : ITodoRepository
{
    private readonly ConcurrentDictionary<Guid, TodoItem> _store = new();

    private ILogger _logger = _loggerFactory.CreateLogger("ToDo List");
    public Task<TodoItem> AddAsync(TodoItem item, CancellationToken ct = default)
    {
        _store[item.Id] = item;
        return Task.FromResult(item);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(_store.TryRemove(id, out _));

    public Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<TodoItem>>(_store.Values.OrderBy(x => x.CreatedAtUtc).ToList());

    public Task<TodoItem?> GetAsync(Guid id, CancellationToken ct = default)
    {
        _logger.LogInformation("todo item ");
        _store.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task<bool> ToggleAsync(Guid id, CancellationToken ct = default)
    {
        if (_store.TryGetValue(id, out var item))
        {
            item.IsDone = !item.IsDone;
            _store[id] = item;
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }
}