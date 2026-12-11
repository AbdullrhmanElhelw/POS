namespace POS.Application.Modules.Cash.Registers;

public interface IRegisterFields
{
    string Name { get; }

    int? ExcludedRegisterId { get; }
}
