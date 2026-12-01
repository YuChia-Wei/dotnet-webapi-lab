using dotnetLab.Application.SimpleDocument.Dtos;

namespace dotnetLab.Application.SimpleDocument.Queries;

/// <summary>將 Wolverine 訊息委派給取得文件用例。</summary>
public sealed class SimpleDataQueryHandler
{
    private readonly IGetSimpleDocumentUseCase _useCase;

    /// <summary>建立文件查詢處理常式。</summary>
    public SimpleDataQueryHandler(IGetSimpleDocumentUseCase useCase)
    {
        this._useCase = useCase;
    }

    /// <summary>取得文件並傳回結果。</summary>
    public Task<SimpleDocumentDto> Handle(SimpleDocQuery request, CancellationToken cancellationToken) =>
        this._useCase.ExecuteAsync(request.SerialId, cancellationToken);
}