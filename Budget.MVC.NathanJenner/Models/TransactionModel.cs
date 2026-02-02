using System.ComponentModel.DataAnnotations;

namespace Budget.MVC.NathanJenner.Models;

public class TransactionModel
{
    public int Id { get; set; }
    [Required]
    [MaxLength(50, ErrorMessage = "Max 50 characters")]
    public string? Name { get; set; }
    [Range(0.01, 10000000, ErrorMessage = "Amount must be a positive number & less than $10,000,000")]
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public int CategoryId { get; set; }// Foreign key property
    public CategoryModel? Category { get; set; } // Navigation property - each Transaction has one Category. Nullable because only want to provide CatId when creating
}
