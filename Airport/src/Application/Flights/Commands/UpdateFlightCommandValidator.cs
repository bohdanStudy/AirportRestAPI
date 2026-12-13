using Domain.Flights;
using FluentValidation;
using FluentValidation.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Commands
{
    public class UpdateFlightCommandValidator : AbstractValidator<UpdateFlightCommand>
    {
        public UpdateFlightCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.FlightNumber).NotEmpty().MinimumLength(3).MaximumLength(10);
            RuleFor(x => x.Origin).NotEmpty().MaximumLength(255);
            RuleFor(x => x.Destination).NotEmpty().MaximumLength(255);
            RuleFor(x => x.Description).MinimumLength(3).MaximumLength(500);
            RuleFor(x => x.DepartureTime).NotEmpty();
            RuleFor(x => x.ArrivalTime).NotEmpty();
            RuleFor(x => x.ArrivalTime).GreaterThan(x => x.DepartureTime);
            RuleFor(x => x.Status).Must(FlightStatus.IsValid).WithMessage("Unknown flight status.");
            RuleFor(x => x.PlaneId).NotEmpty();
            RuleForEach(x => x.PilotIds).NotEmpty();
            RuleFor(x => x.PilotIds).NotEmpty();
            When(x => x.Attributes is not null, () =>
            {
                RuleFor(x => x.Attributes!.Gate).MaximumLength(10);
                RuleFor(x => x.Attributes!.Terminal).MaximumLength(10);
                RuleFor(x => x.Attributes!.BaggageBelt).MaximumLength(10);
                RuleFor(x => x.Attributes!.DelayMinutes).GreaterThanOrEqualTo(0);
            });
        }
    }
}
