using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Pilots.Commands
{
    public class CreatePilotCommandValidator : AbstractValidator<CreatePilotCommand>
    {
        public CreatePilotCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
            RuleFor(x => x.LicenseNumber).NotEmpty().MaximumLength(20);
        }
    }
}
