using Budget.wkktoria.Entities;

namespace Budget.wkktoria.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<Category?> GetByNameAsync(string name);

    Task<List<Category>> GetAllAsync();

    Task DeleteAsync(string name);

    Task AddAsync(Category category);
}