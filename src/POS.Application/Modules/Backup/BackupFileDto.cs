namespace POS.Application.Modules.Backup;

public sealed record BackupFileDto(string FileName, long SizeBytes, DateTime CreatedAtUtc);
