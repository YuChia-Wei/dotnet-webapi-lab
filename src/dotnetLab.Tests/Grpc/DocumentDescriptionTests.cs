using System.Threading;
using System.Threading.Tasks;
using dotnet.GrpcService;
using dotnetLab.Application;
using dotnetLab.Application.SimpleDocument.Dtos;
using dotnetLab.Application.SimpleDocument.Queries;
using dotnetLab.GrpcService.Services;
using dotnetLab.Infrastructure;
using Google.Protobuf;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace dotnetLab.Tests.Grpc;

/// <summary>驗證文件描述在伺服端與用戶端的 protobuf 契約間保留原值。</summary>
public sealed class DocumentDescriptionTests
{
    /// <summary>未設定、空字串與一般描述應產生可區別的回應。</summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("文件描述")]
    public async Task PreservesDescriptionAcrossWireAsync(string? description)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Services.AddCoreApplication();
        builder.Services.AddDataSource();
        builder.Services.AddSingleton<IGetSimpleDocumentUseCase>(new DocumentQuery(description));
        builder.Services.AddTransient<GreeterService>();
        using var host = builder.Build();
        await host.StartAsync();
        try
        {
            using var scope = host.Services.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<GreeterService>();
            var reply = await service.SayHello(new SampleQuery { SerialId = 17 }, null!);
            var received = GrpcGreeterClient.SampleReply.Parser.ParseFrom(reply.ToByteArray());

            Assert.Equal("A17", received.DocumentNum);
            Assert.Equal(description is not null, received.HasDescription);
            if (received.HasDescription)
            {
                Assert.Equal(description, received.Description);
            }
        }
        finally
        {
            await host.StopAsync();
        }
    }

    private sealed class DocumentQuery(string? description) : IGetSimpleDocumentUseCase
    {
        public Task<SimpleDocumentDto> ExecuteAsync(int serialId, CancellationToken cancellationToken) =>
            Task.FromResult(new SimpleDocumentDto { SerialId = serialId, DocumentNum = "A17", Description = description });
    }
}