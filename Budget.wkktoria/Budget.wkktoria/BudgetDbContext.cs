using Microsoft.EntityFrameworkCore;

namespace Budget.wkktoria;

public class BudgetDbContext(DbContextOptions<BudgetDbContext> options) : DbContext(options)
{
}