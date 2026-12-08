using Domain.Pilots;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Pilots.Exceptions
{
    public abstract class PilotException : Exception
    {
        public PilotId PilotId { get; }
        protected PilotException(PilotId pilotId, string message, Exception? innerException = null)
            : base(message, innerException)
        {
            PilotId = pilotId;
        }
    }

    public class PilotAlreadyExistsException : PilotException
    {
        public PilotAlreadyExistsException(PilotId pilotId)
            : base(pilotId, $"Pilot already exists under id {pilotId}") { }
    }

    public class PilotNotFoundException : PilotException
    {
        public PilotNotFoundException(PilotId pilotId)
            : base(pilotId, $"Pilot not found under id {pilotId}") { }
    }

    public class PilotUnhandledException : PilotException
    {
        public PilotUnhandledException(PilotId pilotId, Exception? innerException = null)
            : base(pilotId, $"Unhandled exception under id {pilotId}", innerException) { }
    }
}
