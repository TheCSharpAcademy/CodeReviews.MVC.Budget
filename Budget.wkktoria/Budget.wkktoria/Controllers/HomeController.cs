using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Budget.wkktoria.Models;
using Microsoft.EntityFrameworkCore;

namespace Budget.wkktoria.Controllers;

public class HomeController(BudgetDbContext dbContext) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var transactions = await dbContext.Transactions.ToListAsync();

        return View(transactions);
    }

    [HttpGet]
    public async Task<PartialViewResult> GetTransactionDetails(Guid id)
    {
        var transaction = await dbContext.Transactions.FirstAsync(transaction => transaction.Id == id);
        return PartialView("_TransactionDetails", transaction);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}