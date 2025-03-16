using Budget.wkktoria.Entities;
using Budget.wkktoria.Interfaces.Repositories;
using Budget.wkktoria.Interfaces.Services;
using Budget.wkktoria.Models;

namespace Budget.wkktoria.Services;

public class TransactionService(ITransactionRepository transactionRepository, ICategoryRepository categoryRepository)
    : ITransactionService
{
    public async Task<TransactionViewModel?> GetTransactionByIdAsync(Guid id)
    {
        var transaction = await transactionRepository.GetByIdAsync(id);

        if (transaction == null)
        {
            return null;
        }

        return new TransactionViewModel
        {
            Id = transaction.Id,
            Name = transaction.Name,
            Date = transaction.Date,
            Amount = transaction.Amount,
            Description = transaction.Description,
            CategoryName = transaction.Category?.Name
        };
    }

    public async Task<TransactionDetailsViewModel?> GetTransactionDetailsAsync(Guid id)
    {
        var transaction = await transactionRepository.GetByIdAsync(id);

        if (transaction == null)
        {
            return null;
        }

        return new TransactionDetailsViewModel
        {
            Name = transaction.Name,
            Date = transaction.Date,
            Amount = transaction.Amount,
            Description = transaction.Description
        };
    }

    public async Task<List<TransactionViewModel>> GetAllTransactionsAsync()
    {
        var transactions = await transactionRepository.GetAllAsync();
        return transactions.Select(transaction => new TransactionViewModel
        {
            Id = transaction.Id,
            Name = transaction.Name,
            Date = transaction.Date,
            Amount = transaction.Amount,
            Description = transaction.Description,
            CategoryName = transaction.Category?.Name ?? string.Empty
        }).ToList();
    }

    public async Task DeleteTransactionAsync(Transaction transaction)
    {
        await transactionRepository.DeleteAsync(transaction.Id);
    }

    public async Task CreateTransactionAsync(TransactionCreateViewModel transactionCreateViewModel)
    {
        await transactionRepository.AddAsync(new Transaction
        {
            Id = Guid.NewGuid(),
            Name = transactionCreateViewModel.Name,
            Date = transactionCreateViewModel.Date,
            Amount = transactionCreateViewModel.Amount,
            Description = transactionCreateViewModel.Description,
            Category = await categoryRepository.GetByNameAsync(transactionCreateViewModel.CategoryName) ?? null
        });
    }

    public async Task EditTransactionAsync(TransactionEditViewModel transactionEditViewModel)
    {
        var transactionInDb = await transactionRepository.GetByIdAsync(transactionEditViewModel.Id);

        if (transactionInDb == null)
        {
            return;
        }

        transactionInDb.Name = transactionEditViewModel.Name;
        transactionInDb.Amount = transactionEditViewModel.Amount;
        transactionInDb.Description = transactionEditViewModel.Description;
        transactionInDb.Date = transactionEditViewModel.Date;
        transactionInDb.Category = await categoryRepository.GetByNameAsync(transactionEditViewModel.CategoryName);

        await transactionRepository.UpdateAsync(transactionInDb);
    }
}