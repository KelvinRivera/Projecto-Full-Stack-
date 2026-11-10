using System.ComponentModel.DataAnnotations;

namespace CEMS.Models.ViewModels;

// Allowlisted Category input: only the editable name binds from the browser.
public class CategoryInputModel
{
    [Required]
    [StringLength(100)]
    [Display(Name = "Category name")]
    public string Name { get; set; } = string.Empty;
}
