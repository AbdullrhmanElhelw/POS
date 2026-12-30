using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using POS.Application.Common.Results;
using POS.Application.Modules.Backup;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Backup;

/// <summary>Full compressed backups with BACKUP DATABASE, plus a simple keep-the-newest-N retention policy.</summary>
public sealed class SqlServerBackupService(PosDbContext db, IOptions<BackupOptions> options, ILogger<SqlServerBackupService> logger)
    : IBackupService
{
    private readonly BackupOptions _options = options.Value;

    private bool IsSupported => db.Database.IsSqlServer();

    public Task<BackupStatusDto> GetStatusAsync(CancellationToken cancellationToken)
    {
        var files = ListFiles();
        var status = new BackupStatusDto(
            IsSupported,
            _options.Directory,
            _options.RetentionCount,
            _options.AutomaticEnabled,
            files.Count == 0 ? null : files.Max(f => f.CreatedAtUtc),
            files);
        return Task.FromResult(status);
    }

    public async Task<Result> CreateBackupAsync(CancellationToken cancellationToken)
    {
        if (!IsSupported)
        {
            return Result.Failure(BackupErrors.NotSupported);
        }

        try
        {
            Directory.CreateDirectory(_options.Directory);
            var name = db.Database.GetDbConnection().Database;
            var path = Path.Combine(_options.Directory, $"{name}-{DateTime.UtcNow:yyyyMMdd-HHmmss}.bak");

            // The database name cannot be a parameter, so it is quoted as an identifier; the path is a parameter.
            var quoted = "[" + name.Replace("]", "]]", StringComparison.Ordinal) + "]";
#pragma warning disable EF1002
            await db.Database.ExecuteSqlRawAsync(
                $"BACKUP DATABASE {quoted} TO DISK = {{0}} WITH COMPRESSION, CHECKSUM, INIT",
                [path],
                cancellationToken);
#pragma warning restore EF1002
            ApplyRetention();
            return Result.Success();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Database backup failed");
            return Result.Failure(BackupErrors.Failed);
        }
    }

    public async Task<Result> RestoreBackupAsync(string fileName, CancellationToken cancellationToken)
    {
        if (!IsSupported)
        {
            return Result.Failure(BackupErrors.NotSupported);
        }

        var safeName = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(safeName) || !safeName.EndsWith(".bak", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure(BackupErrors.FileNotFound);
        }

        var path = Path.Combine(_options.Directory, safeName);
        if (!File.Exists(path))
        {
            return Result.Failure(BackupErrors.FileNotFound);
        }

        try
        {
            var name = db.Database.GetDbConnection().Database;
            var quoted = "[" + name.Replace("]", "]]", StringComparison.Ordinal) + "]";
#pragma warning disable EF1002
            await db.Database.ExecuteSqlRawAsync(
                $"USE master; ALTER DATABASE {quoted} SET SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE {quoted} FROM DISK = {{0}} WITH REPLACE; ALTER DATABASE {quoted} SET MULTI_USER;",
                [path],
                cancellationToken);
#pragma warning restore EF1002
            return Result.Success();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Database restore failed for {File}", safeName);
            return Result.Failure(BackupErrors.RestoreFailed);
        }
    }

    private List<BackupFileDto> ListFiles()
    {
        if (!Directory.Exists(_options.Directory))
        {
            return [];
        }

        return new DirectoryInfo(_options.Directory).EnumerateFiles("*.bak")
            .OrderByDescending(f => f.CreationTimeUtc)
            .Select(f => new BackupFileDto(f.Name, f.Length, f.CreationTimeUtc))
            .ToList();
    }

    private void ApplyRetention()
    {
        if (!Directory.Exists(_options.Directory) || _options.RetentionCount <= 0)
        {
            return;
        }

        var old = new DirectoryInfo(_options.Directory).EnumerateFiles("*.bak")
            .OrderByDescending(f => f.CreationTimeUtc)
            .Skip(_options.RetentionCount);
        foreach (var file in old)
        {
            file.Delete();
        }
    }
}
