namespace CEMS.Models.ViewModels;

// Response-specific snapshot of current Registrations for one authorized Event.
// Counts are derived from persisted Registration rows, never stored on Event.
public class OrganizerRegistrationViewModel
{
    public int EventId { get; set; }

    public string EventTitle { get; set; } = string.Empty;

    public int Capacity { get; set; }

    public int CurrentRegistrationCount { get; set; }

    public int RemainingCapacity { get; set; }

    public IReadOnlyList<OrganizerRegistrationParticipantViewModel> Participants { get; set; } =
        Array.Empty<OrganizerRegistrationParticipantViewModel>();
}

public class OrganizerRegistrationParticipantViewModel
{
    public string DisplayName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime RegisteredAt { get; set; }
}
