  using Bookify.PL.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;


namespace Bookify.PL.Filters
{
    public class ValidationFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                .Where(x => x.Value.Errors.Count > 0)
                .SelectMany(kvp => kvp.Value.Errors.Select(e => e.ErrorMessage))
                .ToList();


                var response = ApiResponse<object>.FailureResponse(errors, "Validation Failed");
                context.Result = new BadRequestObjectResult(response);
            }
        }


        public void OnActionExecuted(ActionExecutedContext context)
        {
            // no-op
        }
    }
}

