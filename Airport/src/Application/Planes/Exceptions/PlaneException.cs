using Domain.Planes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Planes.Exceptions
{
    public abstract class PlaneException : Exception
    {
        public PlaneId PlaneId { get; }

        protected PlaneException(PlaneId planeId, string message, Exception? innerException = null)
            : base(message, innerException)
        {
            PlaneId = planeId;
        }
    }

    public class PlaneAlreadyExistsException : PlaneException
    {
        public PlaneAlreadyExistsException(PlaneId planeId)
            : base(planeId, $"Plane already exists under id {planeId}") { }
    }

    public class PlaneNotFoundException : PlaneException
    {
        public PlaneNotFoundException(PlaneId planeId)
            : base(planeId, $"Plane not found under id {planeId}") { }
    }

    public class PlaneUnhandledException : PlaneException
    {
        public PlaneUnhandledException(PlaneId planeId, Exception? innerException = null)
            : base(planeId, $"Unhandled exception under id {planeId}", innerException) { }
    }
}
