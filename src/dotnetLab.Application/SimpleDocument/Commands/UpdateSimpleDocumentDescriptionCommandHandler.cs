using ArchPrecept.Contracts.Application;
using dotnetLab.Application.SimpleDocument.Ports.Out;

namespace dotnetLab.Application.SimpleDocument.Commands;

/// <summary>
/// command handler
/// </summary>
public class UpdateSimpleDocumentDescriptionCommandHandler
{
    private readonly IDomainEventDispatcher _eventDispatcher;
    private readonly ISimpleDocumentRepository _simpleDocumentRepository;

    /// <summary>使用文件儲存庫與領域事件分派器處理描述更新。</summary>
    public UpdateSimpleDocumentDescriptionCommandHandler(
        ISimpleDocumentRepository simpleDocumentRepository,
        IDomainEventDispatcher eventDispatcher)
    {
        this._simpleDocumentRepository = simpleDocumentRepository;
        this._eventDispatcher = eventDispatcher;
    }

    /// <summary>Handles a request</summary>
    /// <param name="request">The request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Response from the request</returns>
    public async ValueTask<bool> Handle(UpdateSimpleDocumentDescriptionCommand request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var simpleDocumentEntity = await this._simpleDocumentRepository.GetAsync(request.SerialId);

        if (simpleDocumentEntity is null)
        {
            return false;
        }

        var @event = simpleDocumentEntity.UpdateDescription(request.Description);

        var isUpdateSuccess = await this._simpleDocumentRepository.UpdateAsync(simpleDocumentEntity);

        if (isUpdateSuccess)
        {
            // 儲存庫已回報更新成功，此時即使呼叫端取消，仍須分派已發生的事件。
            await this._eventDispatcher.DispatchAsync([@event], CancellationToken.None);
        }

        return isUpdateSuccess;
    }
}