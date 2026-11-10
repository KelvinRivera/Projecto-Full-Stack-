using System.ComponentModel.DataAnnotations;

namespace CEMS.Models.ViewModels;

public class EventFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
    [DataType(DataType.MultilineText)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Location is required.")]
    [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters.")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Start date and time is required.")]
    [Display(Name = "Start Date & Time")]
    [DataType(DataType.DateTime)]
    public DateTime StartDateTime { get; set; }

    [Required(ErrorMessage = "End date and time is required.")]
    [Display(Name = "End Date & Time")]
    [DataType(DataType.DateTime)]
    public DateTime EndDateTime { get; set; }

    [Required(ErrorMessage = "Capacity is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be a whole number greater than zero.")]
    [Display(Name = "Participant Capacity")]
    public int Capacity { get; set; }

    public EventStatus Status { get; set; }
    public List<Category> Categories { get; set; } = new();
    public int CurrentRegistrationCount { get; set; }
    public bool IsNew { get; set; }
}
