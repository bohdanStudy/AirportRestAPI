using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Commands
{
    public class DeleteFlightCommandValidator : AbstractValidator<DeleteFlightCommand>
    {
        public DeleteFlightCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Flight Id is required.");
        }
    }
}
