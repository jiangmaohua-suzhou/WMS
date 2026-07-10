using Microsoft.Extensions.DependencyInjection;
using WMS.Application.Interfaces;
using WMS.Application.Services;
using WMS.Infrastructure.Auth;
using WMS.Infrastructure.Messaging;
using WMS.Infrastructure.Persistence;

namespace WMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddSqlSugar(connectionString);

        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IMqttService, MqttService>();
        services.AddScoped<ICorrelationContext, CorrelationContext>();

        services.AddWmsMassTransit();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IWarehouseService, WarehouseService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IInboundOrderService, InboundOrderService>();
        services.AddScoped<IOutboundOrderService, OutboundOrderService>();
        services.AddScoped<IStockTransferService, StockTransferService>();
        services.AddScoped<IStockCheckService, StockCheckService>();

        return services;
    }
}
