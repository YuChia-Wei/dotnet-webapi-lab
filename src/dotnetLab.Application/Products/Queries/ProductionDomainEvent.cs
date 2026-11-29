using ArchPrecept.Contracts.Domain;

namespace dotnetLab.Application.Products.Queries;

/// <summary>記錄商品相關領域事件的身分及發生時間。</summary>
public record ProductionDomainEvent : IDomainEvent
{
    /// <inheritdoc />
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <inheritdoc />
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}