using dotnetLab.Application.Inventories.Dtos;
using dotnetLab.Application.Inventories.Ports.Out;
using dotnetLab.Domain.Inventories;

namespace dotnetLab.Infrastructure.Repositories;

/// <summary>
/// Inventory mock repository
/// </summary>
internal class InventoryMockRepository : IInventoryRepository
{
    /// <inheritdoc />
    public Task<InventoryDto?> GetAsync(Guid inventoryId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var inventory = new Inventory(inventoryId);
        inventory.AdjustItem(Guid.NewGuid(), 10);
        var firstItem = inventory.Items.Single();
        var dto = new InventoryDto
        {
            ProductId = firstItem.ProductId,
            Quantity = firstItem.Quantity
        };

        return Task.FromResult<InventoryDto?>(dto);
    }
}