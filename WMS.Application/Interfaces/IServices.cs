namespace WMS.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(long userId, string username, string role);
}

public interface INotificationService
{
    Task SendToAllAsync(string eventType, object payload, CancellationToken cancellationToken = default);
}

public interface IMqttService
{
    Task PublishAsync(string topic, string payload, CancellationToken cancellationToken = default);
}
