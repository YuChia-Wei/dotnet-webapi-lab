using System;
using System.Threading.Tasks;
using dotnetLab.Application;
using dotnetLab.Application.Inventories.Dtos;
using dotnetLab.Application.Inventories.Queries;
using dotnetLab.Application.Orders.Dtos;
using dotnetLab.Application.Orders.Queries;
using dotnetLab.Application.Products.Dtos;
using dotnetLab.Application.Products.Queries;
using dotnetLab.Application.Shipments.Dtos;
using dotnetLab.Application.Shipments.Queries;
using dotnetLab.Application.SimpleDocument.Commands;
using dotnetLab.Application.SimpleDocument.Dtos;
using dotnetLab.Application.SimpleDocument.Queries;
using dotnetLab.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Wolverine;
using Xunit;

namespace dotnetLab.Tests.Application;

/// <summary>驗證宿主可透過 Wolverine 執行查詢及建立文件的用例。</summary>
public sealed class WolverineUseCaseDispatchTests
{
    /// <summary>從匯流排送出訊息，驗證 handler 探索、用例註冊及回傳值。</summary>
    [Fact]
    public async Task DispatchesQueriesAndCreateDocumentThroughRegisteredHandlersAsync()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Services.AddCoreApplication();
        builder.Services.AddDataSource();
        using var host = builder.Build();
        await host.StartAsync();
        try
        {
            using var scope = host.Services.CreateScope();
            var bus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
            var id = Guid.NewGuid();
            var product = await bus.InvokeAsync<ProductDto>(new GetProductQuery { ProductId = id });
            var inventory = await bus.InvokeAsync<InventoryDto>(new GetInventoryQuery { InventoryId = id });
            var order = await bus.InvokeAsync<OrderDto>(new GetOrderQuery { OrderId = id });
            var shipment = await bus.InvokeAsync<ShipmentDto>(new GetShipmentQuery { ShipmentId = id });
            var document = await bus.InvokeAsync<SimpleDocumentDto>(new SimpleDocQuery { SerialId = 17 });
            var serialId = await bus.InvokeAsync<int>(new InputSimpleDocumentCommand { DocumentNum = "A17" });

            Assert.Equal(id, product.Id);
            Assert.Equal(10, inventory.Quantity);
            Assert.Equal(id, order.Id);
            Assert.Equal(id, shipment.Id);
            Assert.Equal(17, document.SerialId);
            Assert.Equal(123, serialId);
        }
        finally
        {
            await host.StopAsync();
        }
    }
}