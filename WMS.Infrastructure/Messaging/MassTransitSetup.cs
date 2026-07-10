using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WMS.Application.Interfaces;
using WMS.Infrastructure.Consumers;
using WMS.Infrastructure.Options;

namespace WMS.Infrastructure.Messaging;

public static class MassTransitSetup
{
    public static IServiceCollection AddWmsMassTransit(this IServiceCollection services)
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumer<InventoryChangedConsumer>();
            x.AddConsumer<LowStockAlertConsumer>();
            x.AddConsumer<ProcessInboundOrderConsumer>();
            x.AddConsumer<ProcessOutboundOrderConsumer>();
            x.AddConsumer<ProcessStockTransferConsumer>();
            x.AddConsumer<ProcessStockCheckConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                var options = context.GetRequiredService<IOptions<RabbitMqOptions>>().Value;
                cfg.Host(options.Host, (ushort)options.Port, options.VirtualHost, h =>
                {
                    h.Username(options.Username);
                    h.Password(options.Password);
                });
                cfg.ConfigureEndpoints(context);
            });
        });

        services.AddScoped<IEventBus, MassTransitEventBus>();
        return services;
    }
}
