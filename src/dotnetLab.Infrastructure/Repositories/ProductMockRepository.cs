using dotnetLab.Application.Products.Dtos;
using dotnetLab.Application.Products.Ports.Out;
using dotnetLab.Domain.Products;

namespace dotnetLab.Infrastructure.Repositories;

/// <summary>
/// Product mock repository
/// </summary>
internal class ProductMockRepository : IProductRepository
{
    /// <inheritdoc />
    public Task<ProductDto?> GetAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var product = new Product(productId, "Mock Product", 100m, 1.0m, "10x10x10", false);
        var dto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            UnitPrice = product.UnitPrice,
            Weight = product.Weight,
            Dimensions = product.Dimensions,
            RequiresRefrigeration = product.RequiresRefrigeration
        };

        return Task.FromResult<ProductDto?>(dto);
    }
}