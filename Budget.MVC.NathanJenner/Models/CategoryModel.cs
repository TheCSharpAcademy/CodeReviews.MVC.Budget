using System.ComponentModel.DataAnnotations;

namespace Budget.MVC.NathanJenner.Models;

public class CategoryModel
{
    public int Id { get; set; }
    [Required]
    [MaxLength(30, ErrorMessage = "Max 30 characters")]
    public string Name { get; set; }
    public ICollection<TransactionModel> Transactions { get; set; } = []; //cannot be null. This initialises an empty array.
}