using Budget.MVC.NathanJenner.Models;
using Microsoft.EntityFrameworkCore;

namespace Budget.MVC.NathanJenner.Data;

public class TransactionRepository
{
    private readonly ApplicationDbContext _context;
    public TransactionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TransactionModel>> GetAllAsync()
    {
        return await _context.Set<TransactionModel>().ToListAsync();
    }

    public async Task<TransactionModel?> GetByIdAsync(int id)
    {
        return await _context.Set<TransactionModel>().FindAsync(id);
    }

    public async Task AddAsync(TransactionModel entity)
    {
        await _context.Set<TransactionModel>().AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TransactionModel entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Set<TransactionModel>().FindAsync(id);
        if (entity != null)
        {
            _context.Set<TransactionModel>().Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
