using dotnetLab.Application.Orders.Dtos;

namespace dotnetLab.Application.Orders.Queries;

/// <summary>將 Wolverine 訊息委派給取得訂單用例。</summary>
public sealed class GetOrderQueryHandler
{
    private readonly IGetOrderUseCase _useCase;

    /// <summary>建立訂單查詢處理常式。</summary>
    public GetOrderQueryHandler(IGetOrderUseCase useCase)
    {
        this._useCase = useCase;
    }

    /// <summary>取得訂單並傳回結果。</summary>
    public Task<OrderDto?> Handle(GetOrderQuery request, CancellationToken cancellationToken) =>
        this._useCase.ExecuteAsync(request.OrderId, cancellationToken);
}