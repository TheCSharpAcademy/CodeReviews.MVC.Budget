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
}