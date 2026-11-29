using dotnetLab.Application.Inventories.Dtos;

namespace dotnetLab.Application.Inventories.Queries;

/// <summary>將 Wolverine 訊息委派給取得庫存用例。</summary>
public sealed class GetInventoryQueryHandler(IGetInventoryUseCase useCase)
{
    /// <summary>取得庫存並傳回結果。</summary>
    public Task<InventoryDto?> Handle(GetInventoryQuery request, CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(request.InventoryId, cancellationToken);
}