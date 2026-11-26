using CampusHub.Common;
using CampusHub.Common.CQRS;

namespace CampusHub.Feature.Events.GetEventById;

public static class GetEventByIdEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapGet("/{id:guid}", Handle)
        .WithName("GetEventById");

    private static async Task<IResult> Handle(
        Guid id,
        IQueryHandler<GetEventByIdQuery, EventDetails> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetEventByIdQuery(id), cancellationToken);

        return result.IsFailure ? result.Error.ToProblem() : Results.Ok(result.Value);
    }
}
