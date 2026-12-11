namespace POS.Application.Modules.Cash.Registers.Commands.CreateRegister;

public sealed class CreateRegisterCommandValidator(ICashRepository repository)
    : RegisterCommandValidator<CreateRegisterCommand>(repository);
