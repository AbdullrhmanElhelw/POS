namespace POS.Application.Modules.Backup;

/// <summary>What an administrator sees on the backup page.</summary>
public sealed record BackupStatusDto(
    bool IsSupported,
    string Directory,
    int RetentionCount,
    bool AutomaticEnabled,
    DateTime? LastBackupUtc,
    IReadOnlyList<BackupFileDto> Files);
