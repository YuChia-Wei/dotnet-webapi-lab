using ArchPrecept.Contracts.Application;
using dotnetLab.Domain.Orders;

namespace dotnetLab.Application.Orders.Ports.Out;

/// <summary>
/// 訂單 Repository
/// </summary>
public interface IOrderRepository : IAggregateRepository<Order, Guid>
{
}