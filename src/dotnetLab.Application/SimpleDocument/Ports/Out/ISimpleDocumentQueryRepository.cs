using ArchPrecept.Contracts.Application;
using dotnetLab.Application.SimpleDocument.Dtos;

namespace dotnetLab.Application.SimpleDocument.Ports.Out;

/// <summary>依序號查詢文件的讀取模型。</summary>
public interface ISimpleDocumentQueryRepository : IQueryRepository
{
    /// <summary>取得指定序號的文件資料。</summary>
    Task<SimpleDocumentDto?> GetAsync(int serialId, CancellationToken cancellationToken = default);
}