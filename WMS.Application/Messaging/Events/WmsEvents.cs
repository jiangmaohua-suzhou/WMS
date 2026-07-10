using WMS.Application.DTOs.Inventory;
using WMS.Domain.Enums;

namespace WMS.Application.Messaging.Events;

public record InventoryChangedEvent(
    string EventType,
    InventoryNotification Notification,
    string? CorrelationId = null);

public record LowStockAlertEvent(
    long WarehouseId,
    string WarehouseName,
    long ProductId,
    string ProductSku,
    string ProductName,
    int CurrentQuantity,
    int MinStock,
    string? CorrelationId = null);

public record InboundOrderApprovedEvent(
    long OrderId,
    string OrderNo,
    long WarehouseId,
    string Operator,
    List<OrderLineEventItem> Lines,
    string? CorrelationId = null);

public record OutboundOrderApprovedEvent(
    long OrderId,
    string OrderNo,
    long WarehouseId,
    string Operator,
    List<OrderLineEventItem> Lines,
    string? CorrelationId = null);

public record StockTransferApprovedEvent(
    long OrderId,
    string OrderNo,
    long FromWarehouseId,
    long ToWarehouseId,
    string Operator,
    List<OrderLineEventItem> Lines,
    string? CorrelationId = null);

public record StockCheckApprovedEvent(
    long OrderId,
    string OrderNo,
    long WarehouseId,
    string Operator,
    List<StockCheckLineEventItem> Lines,
    string? CorrelationId = null);

public record OrderLineEventItem(long ProductId, int Quantity);

public record StockCheckLineEventItem(long ProductId, int ActualQuantity);

public record OrderStatusChangedEvent(
    string OrderType,
    long OrderId,
    string OrderNo,
    OrderStatus Status,
    string Operator,
    string? CorrelationId = null);
