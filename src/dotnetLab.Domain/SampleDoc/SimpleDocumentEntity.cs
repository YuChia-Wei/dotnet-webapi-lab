using ArchPrecept.Contracts.Domain;
using dotnetLab.Domain.SampleDoc.Events;

namespace dotnetLab.Domain.SampleDoc;

/// <summary>以文件序號識別的範例文件。</summary>
public class SimpleDocumentEntity : IDomainEntity<int>
{
    int IDomainEntity<int>.Id => this.SerialId;

    /// <summary>以文件編號與選填敘述建立文件。</summary>
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public SimpleDocumentEntity(string newDocumentNum, string? newDescription)
    {
        this.DocumentNum = newDocumentNum;
        this.Description = newDescription;
    }

    public SimpleDocumentEntity()
    {
    }

    /// <summary>
    /// 序號
    /// </summary>
    public int SerialId { get; set; }

    /// <summary>
    /// 敘述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 文件編號
    /// </summary>
    public required string DocumentNum { get; set; }

    public SimpleDocumentDescriptionUpdatedEvent UpdateDescription(string? description)
    {
        var simpleDocumentDescriptionUpdatedEvent = new SimpleDocumentDescriptionUpdatedEvent
        {
            SerialId = this.SerialId,
            OldDescription = this.Description,
            NewDescription = description
        };
        this.Description = description;
        return simpleDocumentDescriptionUpdatedEvent;
    }
}