using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Flights.Commands
{
    public class UploadDocumentCommandValidator : AbstractValidator<UploadDocumentCommand>
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
        public UploadDocumentCommandValidator()
        {
            RuleFor(x => x.FlightId).NotEmpty();
            RuleFor(x => x.OriginalName).MaximumLength(255);
            RuleFor(x => x.OriginalName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(name => AllowedExtensions.Contains(Path.GetExtension(name).ToLowerInvariant()))
                .WithMessage("File type is not allowed.");
            RuleFor(x => x.Content).NotNull();
        }
    }
}
