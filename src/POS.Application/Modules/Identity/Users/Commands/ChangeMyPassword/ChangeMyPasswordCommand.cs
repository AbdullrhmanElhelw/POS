using POS.Application.Common.Messaging;

namespace POS.Application.Modules.Identity.Users.Commands.ChangeMyPassword;

/// <summary>Lets any signed-in user change their own password after proving they know the current one.</summary>
public sealed record ChangeMyPasswordCommand(string CurrentPassword, string NewPassword) : ICommand;
