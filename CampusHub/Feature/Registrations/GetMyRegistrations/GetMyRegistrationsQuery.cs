using CampusHub.Common.CQRS;
using CampusHub.Domain.Common;
using CampusHub.Domain.Participants;
using CampusHub.Domain.Registrations;
using CampusHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CampusHub.Feature.Registrations.GetMyRegistrations;

public sealed record GetMyRegistrationsQuery(Guid ParticipantId) : IQuery<IReadOnlyList<MyRegistration>>;

public sealed record MyRegistration(
    Guid RegistrationId,
    Guid EventId,
    string EventTitle,
    DateTime EventStartDate,
    RegistrationStatus Status,
    DateTime RegisteredAtUtc);

public sealed class GetMyRegistrationsHandler(CampusHubDbContext dbContext)
    : IQueryHandler<GetMyRegistrationsQuery, IReadOnlyList<MyRegistration>>
{
    public async Task<Result<IReadOnlyList<MyRegistration>>> HandleAsync(GetMyRegistrationsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!await dbContext.Participants.AnyAsync(p => p.Id == query.ParticipantId, cancellationToken))
        {
            return ParticipantErrors.NotFound;
        }

        var registrations = await (
                from r in dbContext.Registrations.AsNoTracking()
                where r.ParticipantId == query.ParticipantId
                join e in dbContext.Events on r.EventId equals e.Id
                orderby e.DateRange.StartDate
                select new MyRegistration(
                    r.Id, e.Id, e.Title, e.DateRange.StartDate,
                    r.Status, r.RegisteredAtUtc))
            .ToListAsync(cancellationToken);

        // C# has no implicit conversion from an interface type, so Success is explicit.
        return Result<IReadOnlyList<MyRegistration>>.Success(registrations);
    }
}
