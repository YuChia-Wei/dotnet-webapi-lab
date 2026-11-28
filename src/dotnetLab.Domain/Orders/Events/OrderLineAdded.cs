using ArchPrecept.Contracts.Domain;

namespace dotnetLab.Domain.Orders.Events;

/// <summary>
/// 訂單項目添加事件
/// </summary>
public record OrderLineAdded(Guid OrderId, Guid ProductId, string ProductName, decimal UnitPrice, int Quantity) : IDomainEvent
{
    /// <inheritdoc />
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <inheritdoc />
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}