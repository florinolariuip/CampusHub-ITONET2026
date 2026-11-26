using CampusHub.Common.CQRS;
using CampusHub.Domain.Common;
using CampusHub.Domain.Events;
using CampusHub.Domain.Registrations;
using CampusHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CampusHub.Feature.Events.GetEventById;

public sealed record GetEventByIdQuery(Guid EventId) : IQuery<EventDetails>;

public sealed record EventDetails(
    Guid Id,
    string Title,
    string? Description,
    DateTime StartDate,
    DateTime EndDate,
    EventType Type,
    EventStatus Status,
    int Capacity,
    int ConfirmedCount,
    int WaitlistedCount);

public sealed class GetEventByIdHandler(CampusHubDbContext dbContext)
    : IQueryHandler<GetEventByIdQuery, EventDetails>
{
    public async Task<Result<EventDetails>> HandleAsync(GetEventByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        // Selects only the needed columns, without loading the entity.
        var details = await dbContext.Events
            .AsNoTracking()
            .Where(e => e.Id == query.EventId)
            .Select(e => new EventDetails(
                e.Id,
                e.Title,
                e.Description,
                e.DateRange.StartDate,
                e.DateRange.EndDate,
                e.Type,
                e.Status,
                e.Capacity,
                e.Registrations.Count(r => r.Status == RegistrationStatus.Confirmed),
                e.Registrations.Count(r => r.Status == RegistrationStatus.Waitlisted)))
            .FirstOrDefaultAsync(cancellationToken);

        if (details is null)
        {
            return EventErrors.NotFound;
        }

        return details;
    }
}
