using MassTransit;
using WMS.Application.Interfaces;

namespace WMS.Infrastructure.Messaging;

public class MassTransitEventBus(IPublishEndpoint publishEndpoint) : IEventBus
{
    public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class =>
        publishEndpoint.Publish(message, cancellationToken);
}
