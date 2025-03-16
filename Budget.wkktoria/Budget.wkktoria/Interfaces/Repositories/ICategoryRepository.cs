using Budget.wkktoria.Entities;

namespace Budget.wkktoria.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(Guid id);

    Task<Category?> GetByNameAsync(string name);

    Task<List<Category>> GetAllAsync();

    Task DeleteAsync(string name);

    Task AddAsync(Category category);

    Task UpdateAsync(Category category, string newName);
}