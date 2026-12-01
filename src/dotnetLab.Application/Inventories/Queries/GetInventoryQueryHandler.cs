using dotnetLab.Application.Inventories.Dtos;

namespace dotnetLab.Application.Inventories.Queries;

/// <summary>將 Wolverine 訊息委派給取得庫存用例。</summary>
public sealed class GetInventoryQueryHandler
{
    private readonly IGetInventoryUseCase _useCase;

    /// <summary>建立庫存查詢處理常式。</summary>
    public GetInventoryQueryHandler(IGetInventoryUseCase useCase)
    {
        this._useCase = useCase;
    }

    /// <summary>取得庫存並傳回結果。</summary>
    public Task<InventoryDto?> Handle(GetInventoryQuery request, CancellationToken cancellationToken) =>
        this._useCase.ExecuteAsync(request.InventoryId, cancellationToken);
}