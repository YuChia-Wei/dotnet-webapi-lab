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
public sealed class GetSimpleDocumentUseCase(ISimpleDocumentRepository simpleDocumentRepository) : IGetSimpleDocumentUseCase
{
    /// <inheritdoc />
    public async Task<SimpleDocumentDto> ExecuteAsync(int serialId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var sampleData = await simpleDocumentRepository.GetAsync(serialId);

        return new SimpleDocumentDto
        {
            SerialId = sampleData!.SerialId,
            Description = sampleData.Description,
            DocumentNum = sampleData.DocumentNum
        };
    }
}