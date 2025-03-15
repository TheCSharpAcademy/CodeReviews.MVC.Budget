using Budget.wkktoria.Models;

namespace Budget.wkktoria.Interfaces.Services;

public interface ITransactionService
{
    public Task<TransactionDetailsViewModel?> GetTransactionDetailsAsync(Guid id);

    public Task<List<TransactionViewModel>> GetAllTransactionsAsync();
}