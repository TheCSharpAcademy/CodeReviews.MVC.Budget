using System.ComponentModel.DataAnnotations;

namespace Budget.wkktoria.Models;

public class TransactionDetailsViewModel
{
    public required string Name { get; set; }
    
    [Display(Name = "Date of transaction")]
    public DateOnly Date { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }
}