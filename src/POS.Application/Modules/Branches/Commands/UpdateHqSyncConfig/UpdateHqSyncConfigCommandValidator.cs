using FluentValidation;
using POS.Domain.Branches;
using POS.Domain.Settings;

namespace POS.Application.Modules.Branches.Commands.UpdateHqSyncConfig;

public sealed class UpdateHqSyncConfigCommandValidator : AbstractValidator<UpdateHqSyncConfigCommand>
{
    public UpdateHqSyncConfigCommandValidator()
    {
        RuleFor(x => x.NodeRole).IsInEnum();
        RuleFor(x => x.HqUrl).MaximumLength(BusinessSettings.HqUrlMaxLength);

        When(x => x.NodeRole == SystemNodeRole.Branch, () =>
        {
            RuleFor(x => x.HqUrl).NotEmpty().WithMessage(BranchErrors.HqUrlRequired);
            RuleFor(x => x.BranchCode)
                .NotEmpty().WithMessage(BranchErrors.CodeRequired)
                .MaximumLength(Branch.CodeMaxLength).WithMessage(BranchErrors.CodeTooLong);
            RuleFor(x => x.BranchSyncKey)
                .NotEmpty().WithMessage(BranchErrors.SyncKeyRequired)
                .MaximumLength(Branch.SyncKeyMaxLength);
        });
    }
}
