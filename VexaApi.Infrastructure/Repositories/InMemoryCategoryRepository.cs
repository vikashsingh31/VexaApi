using VexaApi.Domain.Entities;
using VexaApi.Domain.Interfaces;

namespace VexaApi.Infrastructure.Repositories;

public class InMemoryCategoryRepository : ICategoryRepository
{
    private readonly List<Category> _categories =
    [
        new() { CategoryId = 1, CategoryName = "Electronics", Description = "Gadgets & accessories", IsActive = true },
        new() { CategoryId = 2, CategoryName = "Apparel", Description = "Custom clothing & wear", IsActive = true }
    ];
    private int _nextId = 3;
    private readonly object _lock = new();

    public Task<List<Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_categories.ToList());
        }
    }

    public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_categories.FirstOrDefault(c => c.CategoryId == id));
        }
    }

    public Task<Category> AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            category.CategoryId = _nextId++;
            _categories.Add(category);
            return Task.FromResult(category);
        }
    }

    public Task UpdateAsync(Category category, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var index = _categories.FindIndex(c => c.CategoryId == category.CategoryId);
            if (index >= 0) _categories[index] = category;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Category category, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            _categories.RemoveAll(c => c.CategoryId == category.CategoryId);
        }
        return Task.CompletedTask;
    }
}