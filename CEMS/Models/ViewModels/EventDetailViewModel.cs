namespace CEMS.Models.ViewModels;

public class EventDetailViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string Location { get; set; } = string.Empty;
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public string OrganizerName { get; set; } = string.Empty;
    public string OrganizerId { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int CurrentRegistrationCount { get; set; }
    public int RemainingCapacity { get; set; }
    public EventStatus Status { get; set; }
    public bool IsUpcoming { get; set; }
    public bool HasStarted { get; set; }
    public bool IsFull { get; set; }
    public bool IsRegistered { get; set; }

    public bool CanRegister =>
        Status == EventStatus.Published
        && !HasStarted
        && !IsFull
        && !IsRegistered;

    public bool CanCancelRegistration =>
        IsRegistered && !HasStarted;

    public string StatusCssClass => Status switch
    {
        EventStatus.Draft => "status-draft",
        EventStatus.Published => "status-published",
        EventStatus.Cancelled => "status-cancelled",
        _ => ""
    };
}
