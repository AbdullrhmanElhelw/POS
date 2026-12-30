using POS.Application.Common.Results;

namespace POS.Application.Modules.Backup;

/// <summary>Creates and lists full database backups. Implemented by Infrastructure for SQL Server.</summary>
public interface IBackupService
{
    Task<BackupStatusDto> GetStatusAsync(CancellationToken cancellationToken);

    Task<Result> CreateBackupAsync(CancellationToken cancellationToken);

    Task<Result> RestoreBackupAsync(string fileName, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Failure(BackupErrors.NotSupported));
}
