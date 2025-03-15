using Budget.wkktoria.Entities;
using Budget.wkktoria.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Budget.wkktoria.Repositories;

public class TransactionRepository(BudgetDbContext dbContext) : ITransactionRepository
{
    public async Task<Transaction?> GetByIdAsync(Guid id)
    {
        return await dbContext.Transactions.FindAsync(id);
    }

    public async Task<List<Transaction>> GetAllAsync()
    {
        return await dbContext.Transactions.ToListAsync();
    }
}