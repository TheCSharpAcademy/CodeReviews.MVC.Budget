using System.ComponentModel.DataAnnotations;

namespace Budget.wkktoria.Models;

public class TransactionDetailsViewModel
{
    [Display(Name = "Date of transaction")]
    public DateOnly Date { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }
}