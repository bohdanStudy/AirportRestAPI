using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Commands
{
    public class CreateFlightCommandValidator : AbstractValidator<CreateFlightCommand>
    {
        public CreateFlightCommandValidator()
        {
            RuleFor(x => x.FlightNumber).NotEmpty().MaximumLength(10);
            RuleFor(x => x.Destination).NotEmpty().MaximumLength(255);
            RuleFor(x => x.DepartureTime).NotEmpty();
            RuleFor(x => x.SeatsCount).InclusiveBetween(1, 1000);
            RuleFor(x => x.Status).IsInEnum();
        }
    }
}
