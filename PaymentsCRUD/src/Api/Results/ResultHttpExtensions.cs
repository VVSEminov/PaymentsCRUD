using Microsoft.AspNetCore.Mvc;
using PaymentsCRUD.src.Shared.Results;

namespace PaymentsCRUD.src.Api.Results
{
    public static class ResultHttpExtensions
    {
        public static IActionResult ToProblem(this ControllerBase controller, ResultError error)
        {
            ArgumentNullException.ThrowIfNull(controller);
            ArgumentNullException.ThrowIfNull(error);

            return controller.Problem(statusCode: MapStatusCode(error), title: error.Message);
        }

        public static IActionResult ToActionResult(this ControllerBase controller, Result result, Func<IActionResult> successFactory)
        {
            ArgumentNullException.ThrowIfNull(controller);
            ArgumentNullException.ThrowIfNull(result);
            ArgumentNullException.ThrowIfNull(successFactory);

            return result.IsSuccess ? successFactory() : controller.ToProblem(result.Error!);
        }

        public static IActionResult ToActionResult<T>(this ControllerBase controller, Result<T> result, Func<T, IActionResult> successFactory)
        {
            ArgumentNullException.ThrowIfNull(controller);
            ArgumentNullException.ThrowIfNull(result);
            ArgumentNullException.ThrowIfNull(successFactory);

            return result.IsSuccess ? successFactory(result.Value!) : controller.ToProblem(result.Error!);
        }

        private static int MapStatusCode(ResultError error) => error.Code switch
        {
            nameof(ResultError.Validation) => StatusCodes.Status400BadRequest,
            nameof(ResultError.NotFound) => StatusCodes.Status404NotFound,
            nameof(ResultError.Conflict) => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };
    }
}