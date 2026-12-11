namespace POS.Infrastructure.Backup;

/// <summary>Bound from the "Backup" configuration section.</summary>
public sealed class BackupOptions
{
    public const string SectionName = "Backup";

    /// <summary>Folder on the SQL Server machine. Use a different disk than the database where possible.</summary>
    public string Directory { get; set; } = @"C:\POSBackups";

    public int RetentionCount { get; set; } = 14;

    public bool AutomaticEnabled { get; set; } = true;

    /// <summary>Local hour of day (0-23) for the automatic daily backup.</summary>
    public int DailyAtHour { get; set; } = 2;
}
