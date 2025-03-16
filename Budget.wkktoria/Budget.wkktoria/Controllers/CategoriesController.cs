using Budget.wkktoria.Entities;
using Budget.wkktoria.Interfaces.Services;
using Budget.wkktoria.Models;
using Microsoft.AspNetCore.Mvc;

namespace Budget.wkktoria.Controllers;

public class CategoriesController(ICategoryService categoryService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var categories = await categoryService.GetAllCategoriesAsync();

        var isAjax = Request.Headers.XRequestedWith == "XMLHttpRequest";
        if (isAjax)
        {
            return PartialView("_CategoriesTable", categories);
        }

        return View(categories);
    }

    [HttpGet]
    public async Task<PartialViewResult> Delete(string name)
    {
        var category = await categoryService.GetCategoryByNameAsync(name);

        if (category == null)
        {
            throw new NullReferenceException("Category not found.");
        }

        return PartialView("_CategoryDeleteForm", category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(CategoryViewModel model)
    {
        if (!await categoryService.CategoryExistsAsync(model.Name))
        {
            throw new NullReferenceException("Category not found.");
        }

        await categoryService.DeleteCategoryAsync(new Category { Name = model.Name });

        return RedirectToAction("Index", "Categories");
    }

    [HttpGet]
    public IActionResult Create()
    {
        return PartialView("_CategoryCreateForm");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryCreateViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (await categoryService.CategoryExistsAsync(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "Category already exists.");
            }
            else
            {
                await categoryService.CreateCategoryAsync(model);
            }
        }

        return PartialView("_CategoryCreateForm", model);
    }

    [HttpGet]
    public async Task<PartialViewResult> Edit(Guid id)
    {
        var category = await categoryService.GetCategoryByIdAsync(id);

        if (category == null)
        {
            throw new NullReferenceException("Category not found.");
        }

        return PartialView("_CategoryEditForm",
            new CategoryEditViewModel { Id = category.Id, Name = category.Name });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryEditViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (await categoryService.CategoryExistsAsync(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "Category already exists.");
            }
            else
            {
                await categoryService.EditCategoryAsync(model);
            }
        }

        return PartialView("_CategoryEditForm", model);
    }
}