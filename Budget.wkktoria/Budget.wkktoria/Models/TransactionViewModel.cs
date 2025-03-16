using System.ComponentModel.DataAnnotations;

namespace Budget.wkktoria.Models;

public class TransactionViewModel
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public DateOnly Date { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    [Display(Name = "Category")] public string? CategoryName { get; set; }
}