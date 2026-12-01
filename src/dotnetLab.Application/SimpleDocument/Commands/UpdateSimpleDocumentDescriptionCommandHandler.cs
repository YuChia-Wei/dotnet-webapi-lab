namespace dotnetLab.Application.SimpleDocument.Commands;

/// <summary>將 Wolverine 訊息委派給更新文件描述用例。</summary>
public sealed class UpdateSimpleDocumentDescriptionCommandHandler
{
    private readonly IUpdateSimpleDocumentDescriptionUseCase _useCase;

    /// <summary>建立文件描述更新處理常式。</summary>
    public UpdateSimpleDocumentDescriptionCommandHandler(IUpdateSimpleDocumentDescriptionUseCase useCase)
    {
        this._useCase = useCase;
    }

    /// <summary>更新文件描述並傳回結果。</summary>
    public Task<bool> Handle(UpdateSimpleDocumentDescriptionCommand request, CancellationToken cancellationToken) =>
        this._useCase.ExecuteAsync(new UpdateSimpleDocumentDescriptionInput(request.SerialId, request.Description), cancellationToken);
}