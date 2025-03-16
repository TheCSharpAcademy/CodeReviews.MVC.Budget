using Budget.wkktoria.Entities;
using Microsoft.EntityFrameworkCore;

namespace Budget.wkktoria;

public class BudgetDbContext(DbContextOptions<BudgetDbContext> options) : DbContext(options)
{
    public DbSet<Transaction> Transactions { get; set; }

    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Transactions)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Category>().HasData(
            new Category
            {
                Name = "Housing"
            },
            new Category
            {
                Name = "Transportation"
            },
            new Category
            {
                Name = "Food"
            },
            new Category
            {
                Name = "Utilities"
            },
            new Category
            {
                Name = "Healthcare"
            },
            new Category
            {
                Name = "Debt Payments"
            },
            new Category
            {
                Name = "Savings"
            },
            new Category
            {
                Name = "Entertainment"
            }
        );
    }
}