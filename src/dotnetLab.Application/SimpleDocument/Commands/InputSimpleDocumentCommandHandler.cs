namespace dotnetLab.Application.SimpleDocument.Commands;

/// <summary>將 Wolverine 訊息委派給建立文件用例。</summary>
public sealed class InputSimpleDocumentCommandHandler(ICreateSimpleDocumentUseCase useCase)
{
    /// <summary>建立文件並傳回結果。</summary>
    public Task<int> Handle(InputSimpleDocumentCommand request, CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(new CreateSimpleDocumentInput(request.DocumentNum, request.Description), cancellationToken);
}