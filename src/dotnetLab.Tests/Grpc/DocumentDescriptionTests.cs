using System;
using System.Threading;
using System.Threading.Tasks;
using dotnet.GrpcService;
using dotnetLab.Application.SimpleDocument.Dtos;
using dotnetLab.Application.SimpleDocument.Queries;
using dotnetLab.GrpcService.Services;
using Google.Protobuf;
using Grpc.Core;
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
        using var cancellation = new CancellationTokenSource();
        var query = new DocumentQuery(description);
        var service = new GreeterService(query);
        var reply = await service.SayHello(new SampleQuery { SerialId = 17 }, new CallContext(cancellation.Token));
        var received = GrpcGreeterClient.SampleReply.Parser.ParseFrom(reply.ToByteArray());

        Assert.Equal(cancellation.Token, query.ReceivedToken);
        Assert.Equal("A17", received.DocumentNum);
        Assert.Equal(description is not null, received.HasDescription);
        if (received.HasDescription)
        {
            Assert.Equal(description, received.Description);
        }
    }

    private sealed class DocumentQuery : IGetSimpleDocumentUseCase
    {
        private readonly string? _description;

        public DocumentQuery(string? description)
        {
            this._description = description;
        }

        public CancellationToken ReceivedToken { get; private set; }

        public Task<SimpleDocumentDto> ExecuteAsync(int serialId, CancellationToken cancellationToken)
        {
            this.ReceivedToken = cancellationToken;
            return Task.FromResult(new SimpleDocumentDto { SerialId = serialId, DocumentNum = $"A{serialId}", Description = this._description });
        }
    }

    private sealed class CallContext : ServerCallContext
    {
        private readonly CancellationToken _cancellationToken;

        public CallContext(CancellationToken cancellationToken)
        {
            this._cancellationToken = cancellationToken;
        }

        protected override CancellationToken CancellationTokenCore => this._cancellationToken;
        protected override string MethodCore => throw new NotSupportedException();
        protected override string HostCore => throw new NotSupportedException();
        protected override string PeerCore => throw new NotSupportedException();
        protected override DateTime DeadlineCore => throw new NotSupportedException();
        protected override Metadata RequestHeadersCore => throw new NotSupportedException();
        protected override Metadata ResponseTrailersCore => throw new NotSupportedException();
        protected override AuthContext AuthContextCore => throw new NotSupportedException();
        protected override Status StatusCore { get; set; }
        protected override WriteOptions? WriteOptionsCore { get; set; }
        protected override ContextPropagationToken CreatePropagationTokenCore(ContextPropagationOptions? options) => throw new NotSupportedException();
        protected override Task WriteResponseHeadersAsyncCore(Metadata responseHeaders) => throw new NotSupportedException();
    }
}