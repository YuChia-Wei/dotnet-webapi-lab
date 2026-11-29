using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using dotnetLab.Application;
using dotnetLab.Application.SimpleDocument.Commands;
using dotnetLab.Application.SimpleDocument.Ports.Out;
using dotnetLab.Domain.SampleDoc;
using dotnetLab.Domain.SampleDoc.Events;
using dotnetLab.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine.Tracking;
using Xunit;

namespace dotnetLab.Tests.Application;

/// <summary>驗證文件命令透過宿主的事件分派器傳送領域事件。</summary>
public sealed class DocumentEventDispatchTests
{
    /// <summary>只有儲存成功時，本機 Wolverine 訂閱者才會收到此次更新的文件描述。</summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DispatchesDescriptionChangeOnlyAfterSuccessfulUpdateAsync(bool saveSucceeds)
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Services.AddCoreApplication();
        builder.Services.AddDataSource();
        if (!saveSucceeds)
        {
            builder.Services.AddScoped<ISimpleDocumentRepository>(_ => new RejectingRepository());
        }

        using var host = builder.Build();
        await host.StartAsync();
        try
        {
            var command = new UpdateSimpleDocumentDescriptionCommand { SerialId = 17, Description = "updated" };
            var (activity, updated) = await host.InvokeMessageAndWaitAsync<bool>(command);

            Assert.Equal(saveSucceeds, updated);
            if (!saveSucceeds)
            {
                Assert.Empty(activity.Sent.MessagesOf<SimpleDocumentDescriptionUpdatedEvent>());
                Assert.Empty(activity.MessageSucceeded.MessagesOf<SimpleDocumentDescriptionUpdatedEvent>());
                return;
            }

            var envelope = activity.MessageSucceeded.SingleEnvelope<SimpleDocumentDescriptionUpdatedEvent>();
            Assert.Equal("local", envelope.Destination!.Scheme);
            var change = Assert.IsType<SimpleDocumentDescriptionUpdatedEvent>(envelope.Message);
            Assert.Equal(17, change.SerialId);
            Assert.Equal("for no db test", change.OldDescription);
            Assert.Equal("updated", change.NewDescription);
            Assert.NotEqual(Guid.Empty, change.EventId);
        }
        finally
        {
            await host.StopAsync();
        }
    }

    private sealed class RejectingRepository : ISimpleDocumentRepository
    {
        public Task<SimpleDocumentEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult<SimpleDocumentEntity?>(new SimpleDocumentEntity("A17", null, id));

        public Task SaveAsync(SimpleDocumentEntity aggregate, CancellationToken cancellationToken = default) =>
            throw new KeyNotFoundException("文件在儲存前已刪除。");
    }
}