using FluentValidation;
using POS.Domain.Leads;

namespace POS.Application.Modules.Leads.Commands.SubmitDemoRequest;

public sealed class SubmitDemoRequestCommandValidator : AbstractValidator<SubmitDemoRequestCommand>
{
    public SubmitDemoRequestCommandValidator()
    {
        RuleFor(x => x.ContactName)
            .NotEmpty().WithMessage(DemoRequestErrors.ContactNameRequired)
            .MaximumLength(DemoRequest.ContactNameMaxLength).WithMessage(DemoRequestErrors.ContactNameTooLong);

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage(DemoRequestErrors.PhoneRequired)
            .MaximumLength(DemoRequest.PhoneMaxLength).WithMessage(DemoRequestErrors.PhoneTooLong);

        RuleFor(x => x.BusinessName)
            .NotEmpty().WithMessage(DemoRequestErrors.BusinessNameRequired)
            .MaximumLength(DemoRequest.BusinessNameMaxLength).WithMessage(DemoRequestErrors.BusinessNameTooLong);

        RuleFor(x => x.BranchCount)
            .InclusiveBetween(1, 500).WithMessage(DemoRequestErrors.BranchCountInvalid);

        RuleFor(x => x.Notes)
            .MaximumLength(DemoRequest.NotesMaxLength).WithMessage(DemoRequestErrors.NotesTooLong)
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}
