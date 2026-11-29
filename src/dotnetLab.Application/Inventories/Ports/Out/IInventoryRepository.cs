using ArchPrecept.Contracts.Application;
using dotnetLab.Application.Inventories.Dtos;

namespace dotnetLab.Application.Inventories.Ports.Out;

/// <summary>
/// 庫存 Repository
/// </summary>
public interface IInventoryRepository : IQueryRepository
{
    /// <summary>
    /// 取得庫存查詢資料
    /// </summary>
    Task<InventoryDto?> GetAsync(Guid inventoryId, CancellationToken cancellationToken = default);
}