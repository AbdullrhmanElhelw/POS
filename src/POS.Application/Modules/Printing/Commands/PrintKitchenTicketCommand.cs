using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Printing.Commands;

public sealed record PrintKitchenTicketCommand(int OrderId, bool Arabic) : IRequest<Result>;
