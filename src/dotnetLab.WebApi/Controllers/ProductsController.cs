using dotnetLab.Application.Products.Queries;
using dotnetLab.WebApi.ApiInfra.ResponseWrapper;
using dotnetLab.WebApi.Controllers.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace dotnetLab.WebApi.Controllers;

/// <summary>
/// 商品相關 API
/// </summary>
[ApiController]
[Route("api/v{version:apiVersion}/products")]
public class ProductsController(IGetProductUseCase useCase) : ControllerBase
{
    /// <summary>
    /// 取得商品
    /// </summary>
    [HttpGet("{productId}")]
    [ProducesResponseType<ApiResponse<ProductViewModel>>(200)]
    public async Task<IActionResult> Get(Guid productId)
    {
        var dto = await useCase.ExecuteAsync(productId, this.HttpContext.RequestAborted);
        if (dto == null)
        {
            return this.NotFound();
        }

        var vm = new ProductViewModel
        {
            Id = dto.Id,
            Name = dto.Name,
            UnitPrice = dto.UnitPrice,
            Weight = dto.Weight,
            Dimensions = dto.Dimensions,
            RequiresRefrigeration = dto.RequiresRefrigeration
        };
        return this.Ok(vm);
    }
}