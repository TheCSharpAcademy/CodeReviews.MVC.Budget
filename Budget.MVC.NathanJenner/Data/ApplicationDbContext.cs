using Budget.MVC.NathanJenner.Models;
using Microsoft.EntityFrameworkCore;

namespace Budget.MVC.NathanJenner.Data;

public class ApplicationDbContext: DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {

    }
    public DbSet<CategoryModel> Categories { get; set; }
    public DbSet<TransactionModel> Transactions { get; set; }
}
