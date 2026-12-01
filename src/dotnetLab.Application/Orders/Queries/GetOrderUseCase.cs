using dotnetLab.Application.Orders.Dtos;
using dotnetLab.Application.Orders.Ports.Out;

namespace dotnetLab.Application.Orders.Queries;

/// <summary>取得訂單的應用層入口。</summary>
public interface IGetOrderUseCase
{
    /// <summary>取得訂單。</summary>
    Task<OrderDto?> ExecuteAsync(Guid orderId, CancellationToken cancellationToken);
}

/// <summary>取得訂單。</summary>
public sealed class GetOrderUseCase : IGetOrderUseCase
{
    private readonly IOrderRepository _orderRepository;

    /// <summary>建立訂單查詢用例。</summary>
    public GetOrderUseCase(IOrderRepository orderRepository)
    {
        this._orderRepository = orderRepository;
    }

    /// <inheritdoc />
    public async Task<OrderDto?> ExecuteAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await this._orderRepository.FindByIdAsync(orderId, cancellationToken);
        if (order == null)
        {
            return null;
        }

        var dto = new OrderDto
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount
        };

        return dto;
    }
}