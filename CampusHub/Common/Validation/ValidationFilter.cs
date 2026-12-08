namespace CampusHub.Common.Validation;

public sealed class ValidationFilter<TRequest> : IEndpointFilter where TRequest : class, IValidatable
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var request = context.Arguments.OfType<TRequest>().FirstOrDefault();

        if (request is null)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["body"] = ["Request body is missing or invalid."]
            });
        }
        
        var validationErrors = request.Validate();
        
        if (validationErrors.Any())
        {
            return TypedResults.ValidationProblem(validationErrors);
        }

        return await next(context);
    }
}