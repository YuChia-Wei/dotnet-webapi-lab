using ArchPrecept.Contracts.Domain;

namespace dotnetLab.Domain.Orders.Events;

/// <summary>
/// 訂單項目數量變更事件
/// </summary>
public record OrderLineQuantityChanged(Guid OrderId, Guid OrderLineId, int OldQuantity, int NewQuantity) : IDomainEvent
{
    /// <inheritdoc />
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <inheritdoc />
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}