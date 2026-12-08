using CampusHub.Common.Validation;
using CampusHub.Domain.Events;

namespace CampusHub.Feature.Events.CreateEvent;

public sealed record CreateEventRequest(
    string Title,
    string? Description,
    DateTime StartDate,
    DateTime EndDate,
    EventType Type,
    int Capacity) : IValidatable
{
    public Dictionary<string, string[]> Validate()
    {
        var errors = new ValidationErrors();

        if (string.IsNullOrWhiteSpace(Title))
            errors.Add(nameof(Title), "Title is required.");

        if (Capacity < 1)
            errors.Add(nameof(Capacity), "Capacity must be at least 1.");

        return errors.ToDictionary();
    }
}
