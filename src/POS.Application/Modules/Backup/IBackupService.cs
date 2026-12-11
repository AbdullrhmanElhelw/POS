using POS.Application.Common.Results;

namespace POS.Application.Modules.Backup;

/// <summary>Creates and lists full database backups. Implemented by Infrastructure for SQL Server.</summary>
public interface IBackupService
{
    Task<BackupStatusDto> GetStatusAsync(CancellationToken cancellationToken);

    Task<Result> CreateBackupAsync(CancellationToken cancellationToken);
}
