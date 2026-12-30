using FluentValidation;

namespace POS.Application.Modules.Backup;

public sealed class RestoreBackupCommandValidator : AbstractValidator<RestoreBackupCommand>
{
    public RestoreBackupCommandValidator()
    {
        RuleFor(x => x.FileName).NotEmpty().WithMessage(BackupErrors.FileNotFound);
    }
}
