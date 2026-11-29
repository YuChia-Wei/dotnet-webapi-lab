using ArchPrecept.Contracts.Application;
using dotnetLab.Application.Products.Dtos;

namespace dotnetLab.Application.Products.Ports.Out;

/// <summary>
/// 商品 Repository
/// </summary>
public interface IProductRepository : IQueryRepository
{
    /// <summary>
    /// 取得商品
    /// </summary>
    Task<ProductDto?> GetAsync(Guid productId, CancellationToken cancellationToken = default);
}