using FluentValidation;
using POS.Domain.Branches;

namespace POS.Application.Modules.Branches.Commands.SaveBranch;

public sealed class SaveBranchCommandValidator : AbstractValidator<SaveBranchCommand>
{
    public SaveBranchCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(BranchErrors.NameRequired)
            .MaximumLength(Branch.NameMaxLength).WithMessage(BranchErrors.NameTooLong);

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage(BranchErrors.CodeRequired)
            .MaximumLength(Branch.CodeMaxLength).WithMessage(BranchErrors.CodeTooLong);

        RuleFor(x => x.PriceTier).IsInEnum().WithMessage(BranchErrors.PriceTierInvalid);
    }
}
