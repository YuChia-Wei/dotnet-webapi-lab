using ArchPrecept.Contracts.Application;
using dotnetLab.Domain.SampleDoc;

namespace dotnetLab.Application.SimpleDocument.Ports.Out;

/// <summary>依文件序號載入與保存文件聚合。更新時若文件已刪除，SaveAsync 會擲出 KeyNotFoundException。</summary>
public interface ISimpleDocumentRepository : IAggregateRepository<SimpleDocumentEntity, int>
{
}