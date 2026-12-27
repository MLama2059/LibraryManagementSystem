using LibraryManagementSystem.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Api.Extensions
{
    public static class ResultExtensions
    {
        public static IActionResult ToProblemResult(this ControllerBase controller, Error error)
        {
            var status = error.Type switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };

            return controller.Problem(statusCode: status, title: error.Code, detail: error.Message);
        }
    }
}
