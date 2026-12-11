using POS.Domain.Settings;

namespace POS.Application.Modules.Settings;

public interface IBusinessSettingsRepository
{
    /// <summary>The settings row, ready to be changed. It is created with defaults the first time.</summary>
    Task<BusinessSettings> GetForUpdateAsync(CancellationToken cancellationToken);

    Task<BusinessSettings?> FindAsync(CancellationToken cancellationToken);
}
