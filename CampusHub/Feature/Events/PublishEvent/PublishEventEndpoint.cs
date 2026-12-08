using CampusHub.Common;
using CampusHub.Common.CQRS;
using CampusHub.Domain.Common;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusHub.Feature.Events.PublishEvent;

public static class PublishEventEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/{id:guid}/publish", Handle)
        .WithName("PublishEvent");

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id,
        ICommandHandler<PublishEventCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new PublishEventCommand(id), cancellationToken);

        if (result.IsFailure)
            return result.Error.ToProblem();

        return TypedResults.NoContent();
    }
}
