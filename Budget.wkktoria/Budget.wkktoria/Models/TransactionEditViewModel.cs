using System.ComponentModel.DataAnnotations;

namespace Budget.wkktoria.Models;

public class TransactionEditViewModel
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(25, MinimumLength = 3)]
    public required string Name { get; set; }

    [Required] [DataType(DataType.Date)] public DateOnly Date { get; set; }

    [Required]
    [DataType(DataType.Currency)]
    [Range(0, double.MaxValue)]
    public decimal Amount { get; set; }

    [StringLength(100, MinimumLength = 3)] public string? Description { get; set; }

    [Display(Name = "Category")]
    [Required]
    [StringLength(25, MinimumLength = 1)]
    public required string CategoryName { get; set; }
}