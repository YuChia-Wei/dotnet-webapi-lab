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
public sealed class GetShipmentUseCase : IGetShipmentUseCase
{
    private readonly IShipmentRepository _shipmentRepository;

    /// <summary>建立貨運查詢用例。</summary>
    public GetShipmentUseCase(IShipmentRepository shipmentRepository)
    {
        this._shipmentRepository = shipmentRepository;
    }

    /// <inheritdoc />
    public async Task<ShipmentDto?> ExecuteAsync(Guid shipmentId, CancellationToken cancellationToken)
    {
        var shipment = await this._shipmentRepository.FindByIdAsync(shipmentId, cancellationToken);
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