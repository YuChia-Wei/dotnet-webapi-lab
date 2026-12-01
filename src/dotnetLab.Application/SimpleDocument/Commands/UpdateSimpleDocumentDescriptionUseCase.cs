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
public sealed class UpdateSimpleDocumentDescriptionUseCase : IUpdateSimpleDocumentDescriptionUseCase
{
    private readonly ISimpleDocumentRepository _simpleDocumentRepository;
    private readonly IDomainEventDispatcher _eventDispatcher;

    /// <summary>建立文件描述更新用例。</summary>
    public UpdateSimpleDocumentDescriptionUseCase(
        ISimpleDocumentRepository simpleDocumentRepository,
        IDomainEventDispatcher eventDispatcher)
    {
        this._simpleDocumentRepository = simpleDocumentRepository;
        this._eventDispatcher = eventDispatcher;
    }

    /// <inheritdoc />
    public async Task<bool> ExecuteAsync(UpdateSimpleDocumentDescriptionInput input, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var simpleDocumentEntity = await this._simpleDocumentRepository.FindByIdAsync(input.SerialId, cancellationToken);

        if (simpleDocumentEntity is null)
        {
            return false;
        }

        simpleDocumentEntity.UpdateDescription(input.Description);
        try
        {
            await this._simpleDocumentRepository.SaveAsync(simpleDocumentEntity, cancellationToken);
        }
        catch (KeyNotFoundException)
        {
            return false;
        }

        // 儲存已完成，呼叫端取消也須分派這次變更。
        await this._eventDispatcher.DispatchAsync(simpleDocumentEntity.DomainEvents, CancellationToken.None);
        simpleDocumentEntity.ClearDomainEvents();
        return true;
    }
}