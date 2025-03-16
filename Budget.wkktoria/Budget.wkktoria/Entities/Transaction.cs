using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Budget.wkktoria.Entities;

public class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [StringLength(25)]
    public required string Name { get; set; }

    [Column(TypeName = "decimal(18, 2)")] public decimal Amount { get; set; }

    [StringLength(100, MinimumLength = 3)] public string? Description { get; set; }

    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    public Category? Category { get; set; }
}