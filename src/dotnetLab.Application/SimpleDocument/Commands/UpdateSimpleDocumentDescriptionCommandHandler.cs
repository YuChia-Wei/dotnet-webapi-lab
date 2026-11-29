namespace dotnetLab.Application.SimpleDocument.Commands;

/// <summary>將 Wolverine 訊息委派給更新文件描述用例。</summary>
public sealed class UpdateSimpleDocumentDescriptionCommandHandler(IUpdateSimpleDocumentDescriptionUseCase useCase)
{
    /// <summary>更新文件描述並傳回結果。</summary>
    public Task<bool> Handle(UpdateSimpleDocumentDescriptionCommand request, CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(new UpdateSimpleDocumentDescriptionInput(request.SerialId, request.Description), cancellationToken);
}