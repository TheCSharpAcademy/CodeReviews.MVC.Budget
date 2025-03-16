using System.ComponentModel.DataAnnotations;

namespace Budget.wkktoria.Entities;

public class Category
{
    [Key] [StringLength(25)] public required string Name { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = [];
}