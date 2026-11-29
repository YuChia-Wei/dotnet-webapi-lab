using dotnetLab.Application.SimpleDocument.Dtos;
using dotnetLab.Application.SimpleDocument.Ports.Out;

namespace dotnetLab.Infrastructure.Repositories;

/// <summary>從本機文件儲存庫取得查詢結果。</summary>
internal class SimpleDocumentQueryRepository(ISimpleDocumentRepository repository) : ISimpleDocumentQueryRepository
{
    /// <inheritdoc />
    public async Task<SimpleDocumentDto?> GetAsync(int serialId, CancellationToken cancellationToken = default)
    {
        var document = await repository.FindByIdAsync(serialId, cancellationToken);
        return document is null ? null : new SimpleDocumentDto
        {
            SerialId = document.Id,
            DocumentNum = document.DocumentNum,
            Description = document.Description
        };
    }
}