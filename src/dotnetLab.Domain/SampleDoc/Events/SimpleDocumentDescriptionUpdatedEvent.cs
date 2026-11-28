using ArchPrecept.Contracts.Domain;

namespace dotnetLab.Domain.SampleDoc.Events;

/// <summary>記錄文件敘述更新前後的內容。</summary>
public record SimpleDocumentDescriptionUpdatedEvent : IDomainEvent
{
    /// <inheritdoc />
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <inheritdoc />
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;

    /// <summary>取得或設定文件序號。</summary>
    public int SerialId { get; set; }

    /// <summary>取得或設定更新前的敘述。</summary>
    public string? OldDescription { get; set; }

    /// <summary>取得或設定更新後的敘述。</summary>
    public string? NewDescription { get; set; }
}