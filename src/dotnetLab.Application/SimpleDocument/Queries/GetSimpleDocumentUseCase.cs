using dotnetLab.Application.SimpleDocument.Dtos;
using dotnetLab.Application.SimpleDocument.Ports.Out;

namespace dotnetLab.Application.SimpleDocument.Queries;

/// <summary>取得文件的應用層入口。</summary>
public interface IGetSimpleDocumentUseCase
{
    /// <summary>取得文件。</summary>
    Task<SimpleDocumentDto> ExecuteAsync(int serialId, CancellationToken cancellationToken);
}

/// <summary>取得文件。</summary>
public sealed class GetSimpleDocumentUseCase : IGetSimpleDocumentUseCase
{
    private readonly ISimpleDocumentQueryRepository _repository;

    /// <summary>建立文件查詢用例。</summary>
    public GetSimpleDocumentUseCase(ISimpleDocumentQueryRepository repository)
    {
        this._repository = repository;
    }

    /// <inheritdoc />
    public async Task<SimpleDocumentDto> ExecuteAsync(int serialId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await this._repository.GetAsync(serialId, cancellationToken)
               ?? throw new KeyNotFoundException($"找不到文件 {serialId}。");
    }
}