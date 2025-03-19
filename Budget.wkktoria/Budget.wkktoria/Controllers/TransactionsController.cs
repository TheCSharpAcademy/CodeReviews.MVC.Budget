using Budget.wkktoria.Entities;
using Budget.wkktoria.Interfaces.Services;
using Budget.wkktoria.Models;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace Budget.wkktoria.Controllers;

public class TransactionsController(ITransactionService transactionService, ICategoryService categoryService)
    : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string transactionName, string selectOption, string selectValue, int? page)
    {
        var transactions = await transactionService.GetAllTransactionsAsync();

        if (!string.IsNullOrEmpty(transactionName))
        {
            transactions = transactions.Where(t => t.Name.ToLower().Contains(transactionName.ToLower()))
                .ToList();
            ViewBag.CurrentTransactionName = transactionName;
        }

        if (!string.IsNullOrEmpty(selectOption) && !string.IsNullOrEmpty(selectValue))
        {
            transactions = selectOption switch
            {
                "Category" => transactions.Where(t => t.CategoryName!.ToLower() == selectValue).ToList(),
                "Date" => transactions.Where(t => t.Date.ToShortDateString() == selectValue).ToList(),
                _ => transactions
            };
            ViewBag.CurrentSelectOption = selectOption;
            ViewBag.CurrentSelectValue = selectValue;
        }

        const int pageSize = 10;
        var pageNumber = page ?? 1;

        var isAjax = Request.Headers.XRequestedWith == "XMLHttpRequest";
        if (isAjax)
        {
            return PartialView("_TransactionsTable", transactions.ToPagedList(pageNumber, pageSize));
        }
        
        return View(transactions.ToPagedList(pageNumber, pageSize));
    }

    [HttpGet]
    public async Task<PartialViewResult> GetTransactionDetails(Guid id)
    {
        var transaction = await transactionService.GetTransactionDetailsAsync(id);

        if (transaction == null)
        {
            throw new NullReferenceException("No transaction found.");
        }

        return PartialView("_TransactionDetails", transaction);
    }

    [HttpGet]
    public async Task<PartialViewResult> Delete(Guid id)
    {
        var transaction = await transactionService.GetTransactionByIdAsync(id);

        if (transaction == null)
        {
            throw new NullReferenceException("No transaction found.");
        }

        return PartialView("_TransactionDeleteForm", transaction);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(TransactionViewModel model)
    {
        var transactionInDb = await transactionService.GetTransactionByIdAsync(model.Id);

        if (transactionInDb == null)
        {
            throw new NullReferenceException("No transaction found.");
        }

        var transactionToDelete = new Transaction
        {
            Id = transactionInDb.Id,
            Name = transactionInDb.Name,
            Amount = transactionInDb.Amount,
            Description = transactionInDb.Description,
            Date = transactionInDb.Date
        };
        await transactionService.DeleteTransactionAsync(transactionToDelete);

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewData["Categories"] = await categoryService.GetAllCategoriesAsync();
        return PartialView("_TransactionCreateForm");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionCreateViewModel model)
    {
        if (ModelState.IsValid)
        {
            await transactionService.CreateTransactionAsync(model);
        }

        ViewData["Categories"] = await categoryService.GetAllCategoriesAsync();
        return PartialView("_TransactionCreateForm", model);
    }

    [HttpGet]
    public async Task<PartialViewResult> Edit(Guid id)
    {
        var transaction = await transactionService.GetTransactionByIdAsync(id);

        if (transaction == null)
        {
            throw new NullReferenceException("No transaction found.");
        }

        ViewData["Categories"] = await categoryService.GetAllCategoriesAsync();
        return PartialView("_TransactionEditForm", new TransactionEditViewModel
        {
            Id = transaction.Id,
            Name = transaction.Name,
            Amount = transaction.Amount,
            Description = transaction.Description,
            Date = transaction.Date,
            CategoryName = transaction.CategoryName ?? string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TransactionEditViewModel model)
    {
        if (ModelState.IsValid)
        {
            await transactionService.EditTransactionAsync(model);
        }

        ViewData["Categories"] = await categoryService.GetAllCategoriesAsync();
        return PartialView("_TransactionEditForm", model);
    }
}