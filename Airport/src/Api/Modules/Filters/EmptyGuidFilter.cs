using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Modules.Errors
{
    public class EmptyGuidFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var errors = context.ActionArguments
                .Where(x => x.Value is Guid guid && guid == Guid.Empty)
                .ToDictionary(x => x.Key, x => new[] { $"The {x.Key} field must not be empty." });

            if (errors.Count == 0)
            {
                return;
            }

            context.Result = new BadRequestObjectResult(new ValidationProblemDetails(errors));
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}