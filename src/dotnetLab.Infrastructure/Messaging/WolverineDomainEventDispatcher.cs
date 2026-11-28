using ArchPrecept.Contracts.Application;
using ArchPrecept.Contracts.Domain;
using Wolverine;

namespace dotnetLab.Infrastructure.Messaging;

/// <summary>透過目前宿主的 Wolverine 路由分派領域事件。</summary>
internal sealed class WolverineDomainEventDispatcher(IMessageBus messageBus) : IDomainEventDispatcher
{
    /// <inheritdoc />
    public async Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken ct = default)
    {
        foreach (var domainEvent in events)
        {
            ct.ThrowIfCancellationRequested();
            await messageBus.PublishAsync(domainEvent);
        }
    }
}