namespace dotnetLab.Application.SimpleDocument.Commands;

/// <summary>將 Wolverine 訊息委派給建立文件用例。</summary>
public sealed class InputSimpleDocumentCommandHandler
{
    private readonly ICreateSimpleDocumentUseCase _useCase;

    /// <summary>建立文件建立處理常式。</summary>
    public InputSimpleDocumentCommandHandler(ICreateSimpleDocumentUseCase useCase)
    {
        this._useCase = useCase;
    }

    /// <summary>建立文件並傳回結果。</summary>
    public Task<int> Handle(InputSimpleDocumentCommand request, CancellationToken cancellationToken) =>
        this._useCase.ExecuteAsync(new CreateSimpleDocumentInput(request.DocumentNum, request.Description), cancellationToken);
}