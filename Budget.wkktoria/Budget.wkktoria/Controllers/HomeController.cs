using System.Diagnostics;
using Budget.wkktoria.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Budget.wkktoria.Models;

namespace Budget.wkktoria.Controllers;

public class HomeController(ITransactionService transactionService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var transactions = await transactionService.GetAllTransactionsAsync();

        var isAjax = Request.Headers.XRequestedWith == "XMLHttpRequest";
        if (isAjax)
        {
            return PartialView("_TransactionsTable", transactions);
        }

        return View(transactions);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}