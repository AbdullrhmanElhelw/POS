using FluentValidation;
using POS.Domain.Settings;

namespace POS.Application.Modules.Settings.Commands.UpdateBusinessSettings;

public sealed class UpdateBusinessSettingsCommandValidator : AbstractValidator<UpdateBusinessSettingsCommand>
{
    public UpdateBusinessSettingsCommandValidator()
    {
        RuleFor(x => x.BusinessName).NotEmpty().WithMessage(SettingsErrors.BusinessNameRequired)
            .MaximumLength(BusinessSettings.NameMaxLength).WithMessage(SettingsErrors.BusinessNameTooLong);
        RuleFor(x => x.TaxRatePercent).InclusiveBetween(0, BusinessSettings.MaxTaxRate).WithMessage(SettingsErrors.TaxRateInvalid);
        RuleFor(x => x.ServiceChargePercent).InclusiveBetween(0, BusinessSettings.MaxTaxRate).WithMessage(SettingsErrors.ServiceChargeInvalid);
        RuleFor(x => x.MaxDiscountPercent).InclusiveBetween(0, 100).WithMessage(SettingsErrors.DiscountLimitInvalid);
        RuleFor(x => x.CurrencySymbol).MaximumLength(BusinessSettings.CurrencyMaxLength).WithMessage(SettingsErrors.CurrencyTooLong);
        RuleFor(x => x.Phone).MaximumLength(BusinessSettings.ContactMaxLength).WithMessage(SettingsErrors.ContactTooLong);
        RuleFor(x => x.Address).MaximumLength(BusinessSettings.ContactMaxLength).WithMessage(SettingsErrors.ContactTooLong);
        RuleFor(x => x.TaxNumber).MaximumLength(BusinessSettings.ContactMaxLength).WithMessage(SettingsErrors.ContactTooLong);
        RuleFor(x => x.ReceiptFooter).MaximumLength(BusinessSettings.FooterMaxLength).WithMessage(SettingsErrors.FooterTooLong);
        RuleFor(x => x.DefaultKitchenPrepMinutes).InclusiveBetween(1, 240);
        RuleFor(x => x.CustomerReceiptLang).Must(l => l is "ar" or "en");
        RuleFor(x => x.KitchenReceiptLang).Must(l => l is "ar" or "en");
    }
}
