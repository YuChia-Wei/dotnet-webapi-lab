using dotnetLab.Application.SimpleDocument.Dtos;

namespace dotnetLab.Application.SimpleDocument.Queries;

/// <summary>將 Wolverine 訊息委派給取得文件用例。</summary>
public sealed class SimpleDataQueryHandler(IGetSimpleDocumentUseCase useCase)
{
    /// <summary>取得文件並傳回結果。</summary>
    public Task<SimpleDocumentDto> Handle(SimpleDocQuery request, CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(request.SerialId, cancellationToken);
}