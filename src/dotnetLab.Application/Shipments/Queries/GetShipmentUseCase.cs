using dotnetLab.Application.Shipments.Dtos;
using dotnetLab.Application.Shipments.Ports.Out;

namespace dotnetLab.Application.Shipments.Queries;

/// <summary>取得貨運的應用層入口。</summary>
public interface IGetShipmentUseCase
{
    /// <summary>取得貨運。</summary>
    Task<ShipmentDto?> ExecuteAsync(Guid shipmentId, CancellationToken cancellationToken);
}

/// <summary>取得貨運。</summary>
public sealed class GetShipmentUseCase(IShipmentRepository shipmentRepository) : IGetShipmentUseCase
{
    /// <inheritdoc />
    public async Task<ShipmentDto?> ExecuteAsync(Guid shipmentId, CancellationToken cancellationToken)
    {
        var shipment = await shipmentRepository.FindByIdAsync(shipmentId, cancellationToken);
        if (shipment == null)
        {
            return null;
        }

        var dto = new ShipmentDto
        {
            Id = shipment.Id,
            TrackingNumber = shipment.TrackingNumber,
            Status = shipment.Status.ToString()
        };

        return dto;
    }
}