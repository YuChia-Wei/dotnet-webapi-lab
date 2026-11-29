using dotnetLab.Application.Inventories.Queries;
using dotnetLab.WebApi.ApiInfra.ResponseWrapper;
using dotnetLab.WebApi.Controllers.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace dotnetLab.WebApi.Controllers;

/// <summary>
/// 庫存相關 API
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/inventories")]
public class InventoriesController(IGetInventoryUseCase useCase) : ControllerBase
{
    /// <summary>
    /// 取得庫存
    /// </summary>
    [HttpGet("{inventoryId}")]
    [ProducesResponseType<ApiResponse<InventoryViewModel>>(200)]
    public async Task<IActionResult> Get(Guid inventoryId)
    {
        var dto = await useCase.ExecuteAsync(inventoryId, this.HttpContext.RequestAborted);
        if (dto == null)
        {
            return this.NotFound();
        }

        var vm = new InventoryViewModel
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity
        };
        return this.Ok(vm);
    }
}