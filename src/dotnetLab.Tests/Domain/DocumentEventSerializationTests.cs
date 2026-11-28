using System;
using System.Text.Json;
using dotnetLab.Domain.SampleDoc.Events;
using Xunit;

namespace dotnetLab.Tests.Domain;

/// <summary>驗證文件事件在加入識別碼與發生時間後的訊息相容性。</summary>
public sealed class DocumentEventSerializationTests
{
    /// <summary>舊訊息可讀取，補上的識別碼與時間在下一次序列化後仍保留。</summary>
    [Fact]
    public void Legacy_document_event_retains_payload_and_round_trips_its_new_metadata()
    {
        const string legacy = """{"SerialId":42,"OldDescription":"舊版","NewDescription":"新版"}""";

        var message = JsonSerializer.Deserialize<SimpleDocumentDescriptionUpdatedEvent>(legacy)!;
        Assert.Equal(42, message.SerialId);
        Assert.Equal("舊版", message.OldDescription);
        Assert.Equal("新版", message.NewDescription);
        Assert.NotEqual(Guid.Empty, message.EventId);
        Assert.Equal(DateTimeKind.Utc, message.OccurredOn.Kind);

        var saved = JsonSerializer.Serialize(message);
        Assert.Equal(message, JsonSerializer.Deserialize<SimpleDocumentDescriptionUpdatedEvent>(saved));
    }
}