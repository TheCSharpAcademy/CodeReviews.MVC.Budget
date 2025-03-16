using System.ComponentModel.DataAnnotations;

namespace Budget.wkktoria.Models;

public class CategoryCreateViewModel
{
    [Required]
    [StringLength(25, MinimumLength = 3)]
    public required string Name { get; set; }
}