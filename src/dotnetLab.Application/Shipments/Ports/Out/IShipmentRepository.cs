using ArchPrecept.Contracts.Application;
using dotnetLab.Domain.Shipments;

namespace dotnetLab.Application.Shipments.Ports.Out;

/// <summary>
/// 貨運 Repository
/// </summary>
public interface IShipmentRepository : IAggregateRepository<Shipment, Guid>
{
}