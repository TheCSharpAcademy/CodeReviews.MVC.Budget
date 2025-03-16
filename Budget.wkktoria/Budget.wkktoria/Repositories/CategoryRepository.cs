using Budget.wkktoria.Entities;
using Budget.wkktoria.Interfaces.Repositories;

namespace Budget.wkktoria.Repositories;

public class CategoryRepository(BudgetDbContext dbContext) : ICategoryRepository
{
    public async Task<Category?> GetByNameAsync(string name)
    {
        return await dbContext.Categories.FindAsync(name);
    }

    public async Task AddAsync(Category category)
    {
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();
    }
}