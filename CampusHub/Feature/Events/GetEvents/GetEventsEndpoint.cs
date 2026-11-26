using CampusHub.Common;
using CampusHub.Common.CQRS;
using CampusHub.Domain.Events;

namespace CampusHub.Feature.Events.GetEvents;

public static class GetEventsEndpoint
{
    // GET /events?page=1&pageSize=20&type=Workshop
    //     &status=Published&fromUtc=...&toUtc=...
    public static void Map(RouteGroupBuilder group) => group.MapGet("/", Handle)
        .WithName("GetEvents");

    private sealed record Request(
        int? Page,
        int? PageSize,
        EventType? Type,
        EventStatus? Status,
        DateTime? FromUtc,
        DateTime? ToUtc);

    private static async Task<IResult> Handle(
        [AsParameters] Request request,
        IQueryHandler<GetEventsQuery, PagedResult<EventSummary>> handler,
        CancellationToken cancellationToken)
    {
        var query = new GetEventsQuery(
            request.Page ?? 1,
            request.PageSize ?? 20,
            request.Type,
            request.Status,
            request.FromUtc,
            request.ToUtc);

        var result = await handler.HandleAsync(query, cancellationToken);

        return result.IsFailure ? result.Error.ToProblem() : Results.Ok(result.Value);
    }
}
