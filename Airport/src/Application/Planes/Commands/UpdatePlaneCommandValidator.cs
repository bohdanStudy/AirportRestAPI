using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Planes.Commands
{
    public class UpdatePlaneCommandValidator : AbstractValidator<UpdatePlaneCommand>
    {
        public UpdatePlaneCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Model).NotEmpty().MaximumLength(255);
            RuleFor(x => x.YearOfManufacture).InclusiveBetween(1900, DateTime.UtcNow.Year);
            RuleFor(x => x.Capacity).InclusiveBetween(1, 1000);
            RuleFor(x => x.Brand).NotEmpty().MaximumLength(255);
        }
    }
}
