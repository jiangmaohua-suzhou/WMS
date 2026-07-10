using WMS.Application.Interfaces;

namespace WMS.Infrastructure.Messaging;

public class CorrelationContext : ICorrelationContext
{
    public string CorrelationId { get; private set; } = Guid.NewGuid().ToString("N");

    public void SetCorrelationId(string correlationId)
    {
        if (!string.IsNullOrWhiteSpace(correlationId))
            CorrelationId = correlationId;
    }
}
