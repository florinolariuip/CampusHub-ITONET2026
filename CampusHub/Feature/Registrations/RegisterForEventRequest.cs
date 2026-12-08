using CampusHub.Common.Validation;

namespace CampusHub.Feature.Registrations;

public sealed record RegisterForEventRequest(Guid EventId, Guid ParticipantId) : IValidatable
{
    public Dictionary<string, string[]> Validate()
    {
        var errors = new ValidationErrors();

        if (EventId == Guid.Empty)
            errors.Add(nameof(EventId), "EventId is required.");

        if (ParticipantId == Guid.Empty)
            errors.Add(nameof(ParticipantId), "ParticipantId is required.");

        return errors.ToDictionary();
    }
}
