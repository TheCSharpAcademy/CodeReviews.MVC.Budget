using Budget.wkktoria.Entities;
using Budget.wkktoria.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Budget.wkktoria.Repositories;

public class CategoryRepository(BudgetDbContext dbContext) : ICategoryRepository
{
    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Category?> GetByNameAsync(string name)
    {
        return await dbContext.Categories.FirstOrDefaultAsync(c => c.Name == name);
    }

    public async Task<List<Category>> GetAllAsync()
    {
        return await dbContext.Categories.ToListAsync();
    }

    public async Task DeleteAsync(string name)
    {
        var categoryToDelete = await GetByNameAsync(name);

        if (categoryToDelete == null)
        {
            return;
        }

        dbContext.Categories.Remove(categoryToDelete);
        await dbContext.SaveChangesAsync();
    }

    public async Task AddAsync(Category category)
    {
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category, string newName)
    {
        if (await GetByNameAsync(category.Name) != null)
        {
            category.Name = newName;
            await dbContext.SaveChangesAsync();
        }
    }
}