using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Pilots.Commands
{
    public class UpdatePilotCommandValidator : AbstractValidator<UpdatePilotCommand>
    {
        public UpdatePilotCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
            RuleFor(x => x.LicenseNumber).NotEmpty().MaximumLength(20);
        }
    }
}
