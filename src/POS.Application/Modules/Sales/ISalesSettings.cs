using POS.Application.Modules.Settings;

namespace POS.Application.Modules.Sales;

/// <summary>Sales behavior chosen by the business owner.</summary>
public interface ISalesSettings
{
    /// <summary>Tax added to every sale, as a percent of the amount after discounts. Zero means no tax.</summary>
    Task<decimal> GetTaxRatePercentAsync(CancellationToken cancellationToken);

    /// <summary>All business settings (invoice prefix, discount limit, currency, receipt details).</summary>
    Task<BusinessSettingsDto> GetAsync(CancellationToken cancellationToken);
}
