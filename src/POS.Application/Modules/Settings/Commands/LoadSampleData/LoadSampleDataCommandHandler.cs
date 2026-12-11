using POS.Application.Common.Abstractions;
using POS.Application.Common.Messaging;
using POS.Application.Common.Results;

namespace POS.Application.Modules.Settings.Commands.LoadSampleData;

public sealed class LoadSampleDataCommandHandler(ISampleDataLoader loader) : IRequestHandler<LoadSampleDataCommand, Result>
{
    public async Task<Result> Handle(LoadSampleDataCommand request, CancellationToken cancellationToken) =>
        await loader.LoadAsync(cancellationToken) ? Result.Success() : Result.Failure("Setup.SampleData.NotEmpty");
}
