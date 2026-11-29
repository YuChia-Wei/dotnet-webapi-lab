using ArchPrecept.Contracts.Domain;
using dotnetLab.Domain.SampleDoc.Events;

namespace dotnetLab.Domain.SampleDoc;

/// <summary>以文件序號為識別碼的文件聚合根。</summary>
public class SimpleDocumentEntity : AggregateRoot<int>
{
    /// <summary>建立尚待儲存的文件，或以已儲存的序號重建文件。</summary>
    public SimpleDocumentEntity(string documentNum, string? description, int serialId = 0) : base(serialId)
    {
        this.DocumentNum = documentNum;
        this.Description = description;
    }

    /// <summary>文件編號。</summary>
    public string DocumentNum { get; }

    /// <summary>文件敘述。</summary>
    public string? Description { get; private set; }

    /// <summary>首次儲存成功時登錄資料庫產生的序號。</summary>
    public void AssignSerialId(int serialId)
    {
        ArgumentOutOfRangeException.ThrowIfZero(serialId);
        if (this.Id != 0)
        {
            throw new InvalidOperationException("已儲存的文件不能重新指定序號。");
        }

        this.Id = serialId;
    }

    /// <summary>更新敘述並記錄待分派的領域事件。</summary>
    public void UpdateDescription(string? description)
    {
        this.AddDomainEvent(new SimpleDocumentDescriptionUpdatedEvent
        {
            SerialId = this.Id,
            OldDescription = this.Description,
            NewDescription = description
        });
        this.Description = description;
    }
}