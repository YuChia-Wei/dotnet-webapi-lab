using ArchPrecept.Contracts.Application;
using ArchPrecept.Contracts.Domain;
using Wolverine;

namespace dotnetLab.Infrastructure.Messaging;

/// <summary>透過目前宿主的 Wolverine 路由分派領域事件。</summary>
internal sealed class WolverineDomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IMessageBus _messageBus;

    /// <summary>初始化領域事件分派器。</summary>
    public WolverineDomainEventDispatcher(IMessageBus messageBus)
    {
        this._messageBus = messageBus;
    }

    /// <inheritdoc />
    public async Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken ct = default)
    {
        foreach (var domainEvent in events)
        {
            ct.ThrowIfCancellationRequested();
            await this._messageBus.PublishAsync(domainEvent);
        }
    }
}