using POS.Application.Common.Messaging;

namespace POS.Application.Modules.Leads.Commands.SubmitDemoRequest;

public sealed record SubmitDemoRequestCommand(
    string ContactName,
    string Phone,
    string BusinessName,
    int BranchCount,
    string? Notes) : ICommand<int>;
