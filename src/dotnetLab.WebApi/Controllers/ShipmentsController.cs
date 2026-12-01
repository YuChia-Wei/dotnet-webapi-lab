using dotnetLab.Application.Shipments.Queries;
using dotnetLab.WebApi.ApiInfra.ResponseWrapper;
using dotnetLab.WebApi.Controllers.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace dotnetLab.WebApi.Controllers;

/// <summary>
/// 貨運相關 API
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/shipments")]
public class ShipmentsController : ControllerBase
{
    private readonly IGetShipmentUseCase _useCase;

    /// <summary>初始化貨運控制器。</summary>
    public ShipmentsController(IGetShipmentUseCase useCase)
    {
        this._useCase = useCase;
    }

    /// <summary>
    /// 取得貨運
    /// </summary>
    /// <param name="shipmentId"></param>
    /// <returns></returns>
    [HttpGet("{shipmentId}")]
    [ProducesResponseType<ApiResponse<ShipmentViewModel>>(200)]
    public async Task<IActionResult> Get(Guid shipmentId)
    {
        var dto = await this._useCase.ExecuteAsync(shipmentId, this.HttpContext.RequestAborted);
        if (dto == null)
        {
            return this.NotFound();
        }

        var vm = new ShipmentViewModel
        {
            Id = dto.Id,
            TrackingNumber = dto.TrackingNumber,
            Status = dto.Status
        };
        return this.Ok(vm);
    }
}