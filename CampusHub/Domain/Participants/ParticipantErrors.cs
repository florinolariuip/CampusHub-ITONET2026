using CampusHub.Domain.Common;

namespace CampusHub.Domain.Participants;

public static class ParticipantErrors
{
    public static readonly Error NotFound = Error.NotFound("Participant.NotFound", "Participant not found.");
}
