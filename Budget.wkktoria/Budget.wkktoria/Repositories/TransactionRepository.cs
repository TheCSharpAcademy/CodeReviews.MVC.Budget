using Budget.wkktoria.Entities;
using Budget.wkktoria.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Budget.wkktoria.Repositories;

public class TransactionRepository(BudgetDbContext dbContext) : ITransactionRepository
{
    public async Task<Transaction?> GetByIdAsync(Guid id)
    {
        return await dbContext.Transactions
            .Include(t => t.Category)
            .SingleOrDefaultAsync(t => t.Id == id);
    }

    public async Task<List<Transaction>> GetAllAsync()
    {
        return await dbContext.Transactions
            .Include(t => t.Category)
            .ToListAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var transactionToDelete = await GetByIdAsync(id);

        if (transactionToDelete == null)
        {
            return;
        }

        dbContext.Transactions.Remove(transactionToDelete);
        await dbContext.SaveChangesAsync();
    }

    public async Task AddAsync(Transaction transaction)
    {
        dbContext.Transactions.Add(transaction);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(Transaction transaction)
    {
        dbContext.Transactions.Update(transaction);
        await dbContext.SaveChangesAsync();
    }
}