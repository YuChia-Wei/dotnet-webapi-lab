using dotnetLab.Application.Products.Dtos;
using dotnetLab.Application.Products.Ports.Out;

namespace dotnetLab.Application.Products.Queries;

/// <summary>取得商品的應用層入口。</summary>
public interface IGetProductUseCase
{
    /// <summary>取得商品。</summary>
    Task<ProductDto?> ExecuteAsync(Guid productId, CancellationToken cancellationToken);
}

/// <summary>取得商品。</summary>
public sealed class GetProductUseCase(IProductRepository productRepository) : IGetProductUseCase
{
    /// <inheritdoc />
    public Task<ProductDto?> ExecuteAsync(Guid productId, CancellationToken cancellationToken) =>
        productRepository.GetAsync(productId, cancellationToken);
}