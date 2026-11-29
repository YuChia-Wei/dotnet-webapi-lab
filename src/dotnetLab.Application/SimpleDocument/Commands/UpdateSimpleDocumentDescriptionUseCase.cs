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
        var simpleDocumentEntity = await simpleDocumentRepository.FindByIdAsync(input.SerialId, cancellationToken);

        if (simpleDocumentEntity is null)
        {
            return false;
        }

        simpleDocumentEntity.UpdateDescription(input.Description);
        try
        {
            await simpleDocumentRepository.SaveAsync(simpleDocumentEntity, cancellationToken);
        }
        catch (KeyNotFoundException)
        {
            return false;
        }

        // 儲存已完成，呼叫端取消也須分派這次變更。
        await eventDispatcher.DispatchAsync(simpleDocumentEntity.DomainEvents, CancellationToken.None);
        simpleDocumentEntity.ClearDomainEvents();
        return true;
    }
}