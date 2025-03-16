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

    public async Task<CategoryViewModel?> GetCategoryByIdAsync(Guid id)
    {
        var category = await categoryRepository.GetByIdAsync(id);

        if (category == null)
        {
            return null;
        }

        return new CategoryViewModel
        {
            Id = category.Id,
            Name = category.Name,
        };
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
            Id = category.Id,
            Name = category.Name
        };
    }

    public async Task<List<CategoryViewModel>> GetAllCategoriesAsync()
    {
        var categories = await categoryRepository.GetAllAsync();
        return categories.Select(category => new CategoryViewModel
        {
            Id = category.Id,
            Name = category.Name
        }).ToList();
    }

    public async Task<bool> CategoryExistsAsync(string name)
    {
        return await categoryRepository.GetByNameAsync(name) != null;
    }

    public async Task EditCategoryAsync(CategoryEditViewModel categoryEditViewModel)
    {
        var categoryInDb = await categoryRepository
            .GetByIdAsync(categoryEditViewModel.Id);

        if (categoryInDb == null)
        {
            return;
        }

        await categoryRepository.UpdateAsync(categoryInDb, categoryEditViewModel.Name);
    }
}