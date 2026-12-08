using CampusHub.Common;
using CampusHub.Common.CQRS;
using CampusHub.Common.Validation;
using CampusHub.Domain.Events;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusHub.Feature.Events.CreateEvent;

public static class CreateEventEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/", Handle)
        .WithName("CreateEvent")
        .AddEndpointFilter<ValidationFilter<CreateEventRequest>>();

    private static async Task<Results<Created<Event>, ProblemHttpResult>> Handle(
        CreateEventRequest request,
        ICommandHandler<CreateEventCommand, Event> handler,
        CancellationToken cancellationToken)
    {
        var command = new CreateEventCommand(
            request.Title,
            request.Description,
            request.StartDate,
            request.EndDate,
            request.Type,
            request.Capacity);

        var result = await handler.HandleAsync(command, cancellationToken);

        if (result.IsFailure)
            return result.Error.ToProblem();

        return TypedResults.Created($"/events/{result.Value.Id}", result.Value);
    }
}
