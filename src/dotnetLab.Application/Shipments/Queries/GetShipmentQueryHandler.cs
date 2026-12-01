using dotnetLab.Application.Shipments.Dtos;

namespace dotnetLab.Application.Shipments.Queries;

/// <summary>將 Wolverine 訊息委派給取得貨運用例。</summary>
public sealed class GetShipmentQueryHandler
{
    private readonly IGetShipmentUseCase _useCase;

    /// <summary>建立貨運查詢處理常式。</summary>
    public GetShipmentQueryHandler(IGetShipmentUseCase useCase)
    {
        this._useCase = useCase;
    }

    /// <summary>取得貨運並傳回結果。</summary>
    public Task<ShipmentDto?> Handle(GetShipmentQuery request, CancellationToken cancellationToken) =>
        this._useCase.ExecuteAsync(request.ShipmentId, cancellationToken);
}