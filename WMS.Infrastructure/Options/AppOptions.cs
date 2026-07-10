namespace WMS.Infrastructure.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Secret { get; set; } = "WMS-Learning-Project-Secret-Key-2026-Must-Be-Long-Enough";
    public string Issuer { get; set; } = "WMS";
    public string Audience { get; set; } = "WMS-Client";
    public int ExpireMinutes { get; set; } = 480;
}

public class RabbitMqOptions
{
    public const string SectionName = "RabbitMQ";
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string VirtualHost { get; set; } = "/";
    public string Username { get; set; } = "guest";
    public string Password { get; set; } = "guest";
}

public class MqttOptions
{
    public const string SectionName = "Mqtt";
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1883;
    public string ClientId { get; set; } = "wms-server";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
