using Application.Planes.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors
{
    public static class PlaneErrorFactory
    {
        public static ObjectResult ToObjectResult(this PlaneException error)
        {
            return new ObjectResult(error.Message)
            {
                StatusCode = error switch
                {
                    PlaneAlreadyExistsException => StatusCodes.Status409Conflict,
                    PlaneNotFoundException => StatusCodes.Status404NotFound,
                    PlaneUnhandledException => StatusCodes.Status500InternalServerError,
                    _ => throw new NotImplementedException("Plane error handler is not implemented.")
                }
            };
        }
    }
}
