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
public sealed class GetProductUseCase : IGetProductUseCase
{
    private readonly IProductRepository _productRepository;

    /// <summary>建立商品查詢用例。</summary>
    public GetProductUseCase(IProductRepository productRepository)
    {
        this._productRepository = productRepository;
    }

    /// <inheritdoc />
    public Task<ProductDto?> ExecuteAsync(Guid productId, CancellationToken cancellationToken) =>
        this._productRepository.GetAsync(productId, cancellationToken);
}