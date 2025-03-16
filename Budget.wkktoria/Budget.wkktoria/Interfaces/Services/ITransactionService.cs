using Budget.wkktoria.Entities;
using Budget.wkktoria.Models;

namespace Budget.wkktoria.Interfaces.Services;

public interface ITransactionService
{
    public Task<TransactionViewModel?> GetTransactionByIdAsync(Guid id);

    public Task<TransactionDetailsViewModel?> GetTransactionDetailsAsync(Guid id);

    public Task<List<TransactionViewModel>> GetAllTransactionsAsync();

    public Task DeleteTransactionAsync(Transaction transaction);

    public Task CreateTransactionAsync(TransactionCreateViewModel transactionCreateViewModel);
    
    public Task EditTransactionAsync(TransactionEditViewModel transactionEditViewModel);
}