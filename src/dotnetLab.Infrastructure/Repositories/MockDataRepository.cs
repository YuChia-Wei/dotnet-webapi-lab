using dotnetLab.Application.SimpleDocument.Ports.Out;
using dotnetLab.CrossCutting.Observability.Tracing;
using dotnetLab.Domain.SampleDoc;

namespace dotnetLab.Infrastructure.Repositories;

[TracingMethod]
internal class MockDataRepository : ISimpleDocumentRepository
{
    /// <inheritdoc />
    public Task<SimpleDocumentEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<SimpleDocumentEntity?>(new SimpleDocumentEntity($"no{id}", "for no db test", id));
    }

    /// <inheritdoc />
    public Task SaveAsync(SimpleDocumentEntity aggregate, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (aggregate.Id == 0)
        {
            aggregate.AssignSerialId(123);
        }

        return Task.CompletedTask;
    }
}