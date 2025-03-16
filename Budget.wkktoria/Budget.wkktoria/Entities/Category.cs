using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Budget.wkktoria.Entities;

[Index(nameof(Name), IsUnique = true)]
public class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [StringLength(25)] public required string Name { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = [];
}