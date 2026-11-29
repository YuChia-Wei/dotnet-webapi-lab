using dotnetLab.Application.SimpleDocument.Ports.Out;
using dotnetLab.Application.SimpleDocument.Dtos;
using Grpc.Net.Client;
using GrpcGreeterClient;

namespace dotnetLab.Infrastructure.Repositories;

internal class GrpcSampleDataRepository : ISimpleDocumentQueryRepository
{
    public async Task<SimpleDocumentDto?> GetAsync(int serialId, CancellationToken cancellationToken = default)
    {
        using var channel = GrpcChannel.ForAddress("https://localhost:7130");
        var client = new Greeter.GreeterClient(channel);
        var result = await client.SayHelloAsync(new SampleQuery
        {
            SerialId = serialId
        }, cancellationToken: cancellationToken);
        return new SimpleDocumentDto
        {
            SerialId = serialId,
            Description = result.HasDescription ? result.Description : null,
            DocumentNum = result.DocumentNum
        };
    }
}