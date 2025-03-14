using Budget.wkktoria.Entities;
using Microsoft.EntityFrameworkCore;

namespace Budget.wkktoria;

public class BudgetDbContext(DbContextOptions<BudgetDbContext> options) : DbContext(options)
{
    public DbSet<Transaction> Transactions { get; set; }
}