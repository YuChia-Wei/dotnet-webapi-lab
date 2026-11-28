using System;
using dotnetLab.Domain.Orders;
using dotnetLab.Domain.Orders.Events;
using Xunit;

namespace dotnetLab.Tests.Domain;

/// <summary>訂單彙整明細的事件，並根據最新數量計算總額。</summary>
public sealed class OrderEventTests
{
    /// <summary>每次明細變更產生一筆事件，移交訂單後清空明細的待處理事件。</summary>
    [Fact]
    public void Changing_line_quantity_transfers_events_to_the_order()
    {
        var order = new Order(Guid.NewGuid(), "王小明");
        var productId = Guid.NewGuid();

        order.AddOrderLine(productId, "冷泡茶", 25m, 2);
        var line = Assert.Single(order.OrderLines);
        var added = Assert.IsType<OrderLineAdded>(Assert.Single(order.DomainEvents));
        Assert.Equal(productId, added.ProductId);
        Assert.Equal(50m, order.TotalAmount);
        Assert.Empty(line.DomainEvents);

        order.ChangeOrderLineQuantity(line.Id, 3);

        Assert.Equal(75m, order.TotalAmount);
        Assert.Empty(line.DomainEvents);
        Assert.Collection(order.DomainEvents,
            first => Assert.Same(added, first),
            second =>
            {
                var changed = Assert.IsType<OrderLineQuantityChanged>(second);
                Assert.Equal(order.Id, changed.OrderId);
                Assert.Equal(line.Id, changed.OrderLineId);
                Assert.Equal((2, 3), (changed.OldQuantity, changed.NewQuantity));
                Assert.NotEqual(Guid.Empty, changed.EventId);
                Assert.NotEqual(added.EventId, changed.EventId);
            });
    }
}