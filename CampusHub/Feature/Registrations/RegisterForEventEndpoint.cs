using CampusHub.Common;
using CampusHub.Common.CQRS;
using CampusHub.Common.Validation;
using CampusHub.Domain.Registrations;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CampusHub.Feature.Registrations;

public static class RegisterForEventEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/", Handle)
        .WithName("RegisterForEvent")
        .AddEndpointFilter<ValidationFilter<RegisterForEventRequest>>();

    private static async Task<Results<Created<Registration>, ProblemHttpResult>> Handle(
        RegisterForEventRequest request,
        ICommandHandler<RegisterForEventCommand, Registration> handler,
        CancellationToken cancellationToken)
    {
        var command = new RegisterForEventCommand(request.EventId, request.ParticipantId);
        var result = await handler.HandleAsync(command, cancellationToken);

        if (result.IsFailure)
            return result.Error.ToProblem();

        return TypedResults.Created($"/registrations/{result.Value.Id}", result.Value);
    }
}
