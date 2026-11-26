using CampusHub.Common;
using CampusHub.Common.CQRS;

namespace CampusHub.Feature.Registrations.GetMyRegistrations;

public static class GetMyRegistrationsEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapGet("/{participantId:guid}/registrations", Handle)
        .WithName("GetMyRegistrations");

    private static async Task<IResult> Handle(
        Guid participantId,
        IQueryHandler<GetMyRegistrationsQuery, IReadOnlyList<MyRegistration>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetMyRegistrationsQuery(participantId), cancellationToken);

        return result.IsFailure ? result.Error.ToProblem() : Results.Ok(result.Value);
    }
}
