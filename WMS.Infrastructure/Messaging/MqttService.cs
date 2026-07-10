using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MQTTnet;
using MQTTnet.Protocol;
using WMS.Application.Interfaces;
using WMS.Infrastructure.Options;

namespace WMS.Infrastructure.Messaging;

public class MqttService : IMqttService, IAsyncDisposable
{
    private readonly MqttOptions _options;
    private readonly ILogger<MqttService> _logger;
    private IMqttClient? _client;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public MqttService(IOptions<MqttOptions> options, ILogger<MqttService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task PublishAsync(string topic, string payload, CancellationToken cancellationToken = default)
    {
        try
        {
            await EnsureConnectedAsync(cancellationToken);
            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(payload)
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();

            await _client!.PublishAsync(message, cancellationToken);
            _logger.LogInformation("MQTT published to {Topic}", topic);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "MQTT publish failed for topic {Topic}", topic);
        }
    }

    private async Task EnsureConnectedAsync(CancellationToken cancellationToken)
    {
        if (_client is { IsConnected: true }) return;

        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            if (_client is { IsConnected: true }) return;

            var factory = new MqttClientFactory();
            _client = factory.CreateMqttClient();
            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(_options.Host, _options.Port)
                .WithClientId(_options.ClientId)
                .Build();

            await _client.ConnectAsync(options, cancellationToken);
            _logger.LogInformation("MQTT connected to {Host}:{Port}", _options.Host, _options.Port);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_client is { IsConnected: true })
            await _client.DisconnectAsync();
        _client?.Dispose();
        _semaphore.Dispose();
    }
}
