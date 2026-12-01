using dotnetLab.Application.Inventories.Dtos;
using dotnetLab.Application.Inventories.Ports.Out;

namespace dotnetLab.Application.Inventories.Queries;

/// <summary>取得庫存的應用層入口。</summary>
public interface IGetInventoryUseCase
{
    /// <summary>取得庫存。</summary>
    Task<InventoryDto?> ExecuteAsync(Guid inventoryId, CancellationToken cancellationToken);
}

/// <summary>取得庫存。</summary>
public sealed class GetInventoryUseCase : IGetInventoryUseCase
{
    private readonly IInventoryRepository _inventoryRepository;

    /// <summary>建立庫存查詢用例。</summary>
    public GetInventoryUseCase(IInventoryRepository inventoryRepository)
    {
        this._inventoryRepository = inventoryRepository;
    }

    /// <inheritdoc />
    public Task<InventoryDto?> ExecuteAsync(Guid inventoryId, CancellationToken cancellationToken) =>
        this._inventoryRepository.GetAsync(inventoryId, cancellationToken);
}