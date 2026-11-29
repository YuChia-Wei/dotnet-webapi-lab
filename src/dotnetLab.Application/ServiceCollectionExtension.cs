using dotnetLab.Application.Inventories.Queries;
using dotnetLab.Application.Orders.Queries;
using dotnetLab.Application.Products.Queries;
using dotnetLab.Application.Shipments.Queries;
using dotnetLab.Application.SimpleDocument.Commands;
using dotnetLab.Application.SimpleDocument.Queries;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace dotnetLab.Application;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddCoreApplication(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IGetInventoryUseCase, GetInventoryUseCase>();
        serviceCollection.AddScoped<IGetOrderUseCase, GetOrderUseCase>();
        serviceCollection.AddScoped<IGetProductUseCase, GetProductUseCase>();
        serviceCollection.AddScoped<IGetShipmentUseCase, GetShipmentUseCase>();
        serviceCollection.AddScoped<ICreateSimpleDocumentUseCase, CreateSimpleDocumentUseCase>();
        serviceCollection.AddScoped<IUpdateSimpleDocumentDescriptionUseCase, UpdateSimpleDocumentDescriptionUseCase>();
        serviceCollection.AddScoped<IGetSimpleDocumentUseCase, GetSimpleDocumentUseCase>();

        // 註冊 Wolverine
        serviceCollection.AddWolverine(options =>
        {
            // 指定組件位置
            // 因為目前類別就位於 use case，因此指定自己，避免因業務邏輯的變更而影響元件掃描
            options.Discovery.IncludeAssembly(typeof(ServiceCollectionExtension).Assembly);
        });
        // 另外的註冊方式是要使用 builder host 去註冊，讓系統去掃描所有有使用到 IMessageBus 介面，或有符合 Handler 實作命名的類別並自動註冊
        // builder.Host.UseWolverine();

        return serviceCollection;
    }
}