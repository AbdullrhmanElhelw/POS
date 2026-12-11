namespace POS.Application.Modules.Cash.Registers.Commands.UpdateRegister;

public sealed class UpdateRegisterCommandValidator(ICashRepository repository)
    : RegisterCommandValidator<UpdateRegisterCommand>(repository);
