using Microsoft.EntityFrameworkCore;
using POS.Application.Modules.Settings;
using POS.Domain.Settings;
using POS.Infrastructure.Persistence;

namespace POS.Infrastructure.Settings;

public sealed class BusinessSettingsRepository(PosDbContext db) : IBusinessSettingsRepository
{
    public Task<BusinessSettings?> FindAsync(CancellationToken cancellationToken) =>
        db.BusinessSettings.AsNoTracking().OrderBy(s => s.Id).FirstOrDefaultAsync(cancellationToken);

    public async Task<BusinessSettings> GetForUpdateAsync(CancellationToken cancellationToken)
    {
        var settings = await db.BusinessSettings.OrderBy(s => s.Id).FirstOrDefaultAsync(cancellationToken);
        if (settings is null)
        {
            settings = BusinessSettings.CreateDefault();
            db.BusinessSettings.Add(settings);
        }

        return settings;
    }
}
