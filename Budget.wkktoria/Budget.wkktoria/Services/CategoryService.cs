using Budget.wkktoria.Entities;
using Budget.wkktoria.Interfaces.Repositories;
using Budget.wkktoria.Interfaces.Services;
using Budget.wkktoria.Models;

namespace Budget.wkktoria.Services;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public async Task CreateCategoryAsync(CategoryCreateViewModel categoryCreateViewModel)
    {
        await categoryRepository.AddAsync(new Category
        {
            Name = categoryCreateViewModel.Name,
        });
    }

    public async Task<bool> CategoryExistsAsync(string name)
    {
        return await categoryRepository.GetByNameAsync(name) != null;
    }
}