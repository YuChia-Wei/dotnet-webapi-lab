using dotnetLab.Application.Products.Dtos;

namespace dotnetLab.Application.Products.Queries;

/// <summary>將 Wolverine 訊息委派給取得商品用例。</summary>
public sealed class GetProductQueryHandler(IGetProductUseCase useCase)
{
    /// <summary>取得商品並傳回結果。</summary>
    public Task<ProductDto?> Handle(GetProductQuery request, CancellationToken cancellationToken) =>
        useCase.ExecuteAsync(request.ProductId, cancellationToken);
}