using POS.Application.Common.Messaging;

namespace POS.Application.Modules.Settings.Queries.GetBusinessSettings;

/// <summary>Open to every signed-in user: the invoice header and the POS screen need it.</summary>
public sealed record GetBusinessSettingsQuery : IQuery<BusinessSettingsDto>;
