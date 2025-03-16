using Budget.wkktoria.Entities;
using Budget.wkktoria.Models;

namespace Budget.wkktoria.Interfaces.Services;

public interface ICategoryService
{
    public Task<CategoryViewModel?> GetCategoryByIdAsync(Guid id);

    public Task<CategoryViewModel?> GetCategoryByNameAsync(string name);

    public Task<List<CategoryViewModel>> GetAllCategoriesAsync();

    public Task DeleteCategoryAsync(Category category);

    public Task CreateCategoryAsync(CategoryCreateViewModel categoryCreateViewModel);

    public Task<bool> CategoryExistsAsync(string name);

    public Task EditCategoryAsync(CategoryEditViewModel categoryEditViewModel);
}