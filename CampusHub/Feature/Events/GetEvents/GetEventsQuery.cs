using CampusHub.Common;
using CampusHub.Common.CQRS;
using CampusHub.Domain.Common;
using CampusHub.Domain.Events;
using CampusHub.Domain.Registrations;
using CampusHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CampusHub.Feature.Events.GetEvents;

public sealed record GetEventsQuery(
    int Page,
    int PageSize,
    EventType? Type,
    EventStatus? Status,
    DateTime? FromUtc,
    DateTime? ToUtc) : IQuery<PagedResult<EventSummary>>;

public sealed record EventSummary(
    Guid Id,
    string Title,
    string? Description,
    DateTime StartDate,
    DateTime EndDate,
    EventType Type,
    EventStatus Status,
    int Capacity,
    int RegisteredCount);

public sealed class GetEventsHandler(CampusHubDbContext dbContext)
    : IQueryHandler<GetEventsQuery, PagedResult<EventSummary>>
{
    private const int MaxPageSize = 100;

    public async Task<Result<PagedResult<EventSummary>>> HandleAsync(GetEventsQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);

        var events = dbContext.Events.AsNoTracking();

        if (query.Type is { } type)
        {
            events = events.Where(e => e.Type == type);
        }

        if (query.Status is { } status)
        {
            events = events.Where(e => e.Status == status);
        }

        // An event is included if it overlaps the [from, to] interval.
        if (query.FromUtc is { } from)
        {
            var fromUtc = ToUtc(from);
            events = events.Where(e => e.DateRange.EndDate >= fromUtc);
        }

        if (query.ToUtc is { } to)
        {
            var toUtc = ToUtc(to);
            events = events.Where(e => e.DateRange.StartDate <= toUtc);
        }

        var totalCount = await events.CountAsync(cancellationToken);

        // N+1 would be: load the events, then count the registrations of each one in a loop.
        // Count inside Select is translated into a single SELECT with a subquery.
        var items = await events
            .OrderBy(e => e.DateRange.StartDate)
            .ThenBy(e => e.Id)
            .Skip((int)Math.Min((long)(page - 1) * pageSize, int.MaxValue))
            .Take(pageSize)
            .Select(e => new EventSummary(
                e.Id,
                e.Title,
                e.Description,
                e.DateRange.StartDate,
                e.DateRange.EndDate,
                e.Type,
                e.Status,
                e.Capacity,
                e.Registrations.Count(r => r.Status == RegistrationStatus.Confirmed)))
            .ToListAsync(cancellationToken);

        return new PagedResult<EventSummary>(items, page, pageSize, totalCount);
    }

    // Values from the query string without a time zone are treated as UTC.
    private static DateTime ToUtc(DateTime value) => value.Kind == DateTimeKind.Unspecified
        ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
        : value.ToUniversalTime();
}
