using Application.Pilots.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors
{
    public static class PilotErrorFactory
    {
        public static ObjectResult ToObjectResult(this PilotException error)
        {
            return new ObjectResult(error.Message)
            {
                StatusCode = error switch
                {
                    PilotAlreadyExistsException => StatusCodes.Status409Conflict,
                    PilotNotFoundException => StatusCodes.Status404NotFound,
                    PilotUnhandledException => StatusCodes.Status500InternalServerError,
                    _ => throw new NotImplementedException("Pilot error handler is not implemented.")
                }
            };
        }
    }
}
