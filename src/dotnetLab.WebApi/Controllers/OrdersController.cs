using dotnetLab.Application.Orders.Queries;
using dotnetLab.WebApi.ApiInfra.ResponseWrapper;
using dotnetLab.WebApi.Controllers.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace dotnetLab.WebApi.Controllers;

/// <summary>
/// 訂單相關 API
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/orders")]
public class OrdersController(IGetOrderUseCase useCase) : ControllerBase
{
    /// <summary>
    /// 取得訂單
    /// </summary>
    /// <param name="orderId"></param>
    /// <returns></returns>
    [HttpGet("{orderId}")]
    [ProducesResponseType<ApiResponse<OrderViewModel>>(200)]
    public async Task<IActionResult> Get(Guid orderId)
    {
        var dto = await useCase.ExecuteAsync(orderId, this.HttpContext.RequestAborted);
        if (dto == null)
        {
            return this.NotFound();
        }

        var vm = new OrderViewModel
        {
            Id = dto.Id,
            CustomerName = dto.CustomerName,
            OrderDate = dto.OrderDate,
            TotalAmount = dto.TotalAmount
        };
        return this.Ok(vm);
    }
}