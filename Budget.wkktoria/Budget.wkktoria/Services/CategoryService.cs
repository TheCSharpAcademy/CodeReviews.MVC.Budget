using Budget.wkktoria.Entities;
using Budget.wkktoria.Interfaces.Repositories;
using Budget.wkktoria.Interfaces.Services;
using Budget.wkktoria.Models;

namespace Budget.wkktoria.Services;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public async Task DeleteCategoryAsync(Category category)
    {
        await categoryRepository.DeleteAsync(category.Name);
    }

    public async Task CreateCategoryAsync(CategoryCreateViewModel categoryCreateViewModel)
    {
        await categoryRepository.AddAsync(new Category
        {
            Name = categoryCreateViewModel.Name,
        });
    }

    public async Task<CategoryViewModel?> GetCategoryByNameAsync(string name)
    {
        var category = await categoryRepository.GetByNameAsync(name);

        if (category == null)
        {
            return null;
        }

        return new CategoryViewModel
        {
            Name = category.Name
        };
    }

    public async Task<List<CategoryViewModel>> GetAllCategoriesAsync()
    {
        var categories = await categoryRepository.GetAllAsync();
        return categories.Select(category => new CategoryViewModel
        {
            Name = category.Name
        }).ToList();
    }

    public async Task<bool> CategoryExistsAsync(string name)
    {
        return await categoryRepository.GetByNameAsync(name) != null;
    }
}