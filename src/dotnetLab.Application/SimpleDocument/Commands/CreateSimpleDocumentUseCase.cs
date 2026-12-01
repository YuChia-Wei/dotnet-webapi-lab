using dotnetLab.Application.SimpleDocument.Ports.Out;
using dotnetLab.Domain.SampleDoc;

namespace dotnetLab.Application.SimpleDocument.Commands;

/// <summary>建立文件所需的資料。</summary>
public sealed record CreateSimpleDocumentInput(string DocumentNum, string? Description);

/// <summary>建立文件的應用層入口。</summary>
public interface ICreateSimpleDocumentUseCase
{
    /// <summary>建立文件。</summary>
    Task<int> ExecuteAsync(CreateSimpleDocumentInput input, CancellationToken cancellationToken);
}

/// <summary>建立文件。</summary>
public sealed class CreateSimpleDocumentUseCase : ICreateSimpleDocumentUseCase
{
    private readonly ISimpleDocumentRepository _simpleDocumentRepository;

    /// <summary>建立文件建立用例。</summary>
    public CreateSimpleDocumentUseCase(ISimpleDocumentRepository simpleDocumentRepository)
    {
        this._simpleDocumentRepository = simpleDocumentRepository;
    }

    /// <inheritdoc />
    public async Task<int> ExecuteAsync(CreateSimpleDocumentInput input, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var sampleData = new SimpleDocumentEntity(input.DocumentNum, input.Description);

        await this._simpleDocumentRepository.SaveAsync(sampleData, cancellationToken);
        return sampleData.Id;
    }
}