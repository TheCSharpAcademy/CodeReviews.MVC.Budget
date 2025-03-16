using Budget.wkktoria.Entities;

namespace Budget.wkktoria.Interfaces.Repositories;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid id);

    Task<List<Transaction>> GetAllAsync();

    Task DeleteAsync(Guid id);

    Task AddAsync(Transaction transaction);

    Task UpdateAsync(Transaction transaction);
}