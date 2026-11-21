using OnlineStore.Api.Services;

namespace OnlineStore.Api.Endpoints;

public static class ApiErrors
{
    public static async Task<IResult> ExecuteAsync(Func<Task<IResult>> action)
    {
        try
        {
            return await action();
        }
        catch (ArgumentException ex)
        {
            return Results.Problem(
                title: "Invalid request",
                detail: ex.Message.Split(" (Parameter")[0],
                statusCode: StatusCodes.Status400BadRequest);
        }
        catch (StateConflictException ex)
        {
            return Results.Problem(
                title: "State conflict",
                detail: ex.Message,
                statusCode: StatusCodes.Status409Conflict);
        }
    }

    public static IResult NotFound(Guid id) => Results.Problem(
        title: "Resource not found",
        detail: $"Resource {id} does not exist.",
        statusCode: StatusCodes.Status404NotFound);
}
