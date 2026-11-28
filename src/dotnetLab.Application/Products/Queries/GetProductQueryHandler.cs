using ArchPrecept.Contracts.Domain;
using dotnetLab.Application.Products.Dtos;
using dotnetLab.Application.Products.Ports.Out;

namespace dotnetLab.Application.Products.Queries;

/// <summary>
/// 取得商品處理程序
/// </summary>
public class GetProductQueryHandler
{
    private readonly IProductRepository _productRepository;

    /// <summary>
    /// ctor
    /// </summary>
    public GetProductQueryHandler(IProductRepository productRepository)
    {
        this._productRepository = productRepository;
    }

    /// <summary>
    /// 取得商品
    /// </summary>
    public async ValueTask<ProductDto?> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var product = await this._productRepository.GetAsync(request.ProductId);
        if (product == null)
        {
            return null;
        }

        var dto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            UnitPrice = product.UnitPrice,
            Weight = product.Weight,
            Dimensions = product.Dimensions,
            RequiresRefrigeration = product.RequiresRefrigeration
        };

        return dto;
    }
}

/// <summary>記錄商品相關領域事件的身分及發生時間。</summary>
public record ProductionDomainEvent : IDomainEvent
{
    /// <inheritdoc />
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <inheritdoc />
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}