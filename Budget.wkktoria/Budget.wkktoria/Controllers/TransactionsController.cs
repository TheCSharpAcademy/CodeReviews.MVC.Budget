using Budget.wkktoria.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Budget.wkktoria.Controllers;

public class TransactionsController(ITransactionService transactionService) : Controller
{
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
}