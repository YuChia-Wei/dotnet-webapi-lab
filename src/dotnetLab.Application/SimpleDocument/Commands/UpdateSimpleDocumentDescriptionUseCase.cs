using ArchPrecept.Contracts.Application;
using dotnetLab.Application.SimpleDocument.Ports.Out;

namespace dotnetLab.Application.SimpleDocument.Commands;

/// <summary>更新文件描述所需的資料。</summary>
public sealed record UpdateSimpleDocumentDescriptionInput(int SerialId, string? Description);

/// <summary>更新文件描述的應用層入口。</summary>
public interface IUpdateSimpleDocumentDescriptionUseCase
{
    /// <summary>更新文件描述。</summary>
    Task<bool> ExecuteAsync(UpdateSimpleDocumentDescriptionInput input, CancellationToken cancellationToken);
}

/// <summary>更新文件描述。</summary>
public sealed class UpdateSimpleDocumentDescriptionUseCase(
    ISimpleDocumentRepository simpleDocumentRepository,
    IDomainEventDispatcher eventDispatcher) : IUpdateSimpleDocumentDescriptionUseCase
{
    /// <inheritdoc />
    public async Task<bool> ExecuteAsync(UpdateSimpleDocumentDescriptionInput input, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var simpleDocumentEntity = await simpleDocumentRepository.GetAsync(input.SerialId);

        if (simpleDocumentEntity is null)
        {
            return false;
        }

        var @event = simpleDocumentEntity.UpdateDescription(input.Description);

        var isUpdateSuccess = await simpleDocumentRepository.UpdateAsync(simpleDocumentEntity);

        if (isUpdateSuccess)
        {
            // 儲存庫已回報更新成功，此時即使呼叫端取消，仍須分派已發生的事件。
            await eventDispatcher.DispatchAsync([@event], CancellationToken.None);
        }

        return isUpdateSuccess;
    }
}