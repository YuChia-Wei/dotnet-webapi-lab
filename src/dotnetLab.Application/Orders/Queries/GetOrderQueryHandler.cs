using dotnetLab.Application.Orders.Dtos;

namespace dotnetLab.Application.Orders.Queries;

/// <summary>將 Wolverine 訊息委派給取得訂單用例。</summary>
public sealed class GetOrderQueryHandler(IGetOrderUseCase useCase)
{
    /// <summary>取得訂單並傳回結果。</summary>
    public Task<OrderDto?> Handle(GetOrderQuery request, CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(request.OrderId, cancellationToken);
}