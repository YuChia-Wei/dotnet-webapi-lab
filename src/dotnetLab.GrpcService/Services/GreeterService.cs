using dotnet.GrpcService;
using dotnetLab.Application.SimpleDocument.Queries;
using Grpc.Core;

namespace dotnetLab.GrpcService.Services;

/// <summary>提供文件查詢的 gRPC 入口。</summary>
public class GreeterService : Greeter.GreeterBase
{
    private readonly IGetSimpleDocumentUseCase _getDocument;

    /// <summary>使用指定的用例處理文件查詢。</summary>
    public GreeterService(IGetSimpleDocumentUseCase getDocument)
    {
        this._getDocument = getDocument;
    }

    /// <inheritdoc />
    public override async Task<SampleReply> SayHello(SampleQuery request, ServerCallContext context)
    {
        var sampleDto = await this._getDocument.ExecuteAsync(request.SerialId, context.CancellationToken);

        var reply = new SampleReply
        {
            DocumentNum = sampleDto.DocumentNum
        };
        if (sampleDto.Description is { } description)
        {
            reply.Description = description;
        }

        return reply;
    }
}