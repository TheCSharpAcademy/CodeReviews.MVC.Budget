using Budget.wkktoria.Models;

namespace Budget.wkktoria.Interfaces.Services;

public interface ICategoryService
{
    public Task CreateCategoryAsync(CategoryCreateViewModel categoryCreateViewModel);

    public Task<List<CategoryViewModel>> GetAllCategoriesAsync();

    public Task<bool> CategoryExistsAsync(string name);
}