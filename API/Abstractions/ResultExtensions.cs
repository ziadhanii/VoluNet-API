
namespace API.Abstractions;

public static class ResultExtensions
{
    public static ObjectResult ToProblem(this Result result)
    {
        if (result.IsSuccess)
            throw new InvalidOperationException("Cannot convert success result to a problem");

        var problem = Results.Problem(statusCode: result.Error.StatusCode);
        var problemDetails = problem.GetType().GetProperty(nameof(ProblemDetails))!.GetValue(problem) as ProblemDetails;

        problemDetails!.Extensions = new Dictionary<string, object?>
        {
            {
                "errors", new[]
                {
                    result.Error.Code,
                    result.Error.Description
                }
            }
        };

        return new ObjectResult(problemDetails)
        {
            StatusCode = result.Error.StatusCode
        };
    }

    public static IActionResult ToOkOrNoContent<TItem>(this Result<List<TItem>> result)
        => result.IsSuccess
            ? result.Value!.Count > 0 ? new OkObjectResult(result.Value) : new NoContentResult()
            : result.ToProblem();

    public static IActionResult ToOkOrNoContent<TItem>(this Result<IEnumerable<TItem>> result)
        => result.IsSuccess
            ? result.Value!.Any() ? new OkObjectResult(result.Value) : new NoContentResult()
            : result.ToProblem();

    public static IActionResult ToOkOrNoContent<TItem>(this IEnumerable<TItem> items)
        => items.Any() ? new OkObjectResult(items) : new NoContentResult();

    public static IActionResult ToOkOrNoContent(this Result<ListingResult> result)
        => result.IsSuccess
            ? result.Value!.HasContent ? new OkObjectResult(result.Value.Content) : new NoContentResult()
            : result.ToProblem();

    public static IActionResult ToNoContentOrProblem(this Result result)
        => result.IsSuccess ? new NoContentResult() : result.ToProblem();
}
