using System.Text.Json;
using MassTransit;
using Microsoft.Extensions.Logging;
using WMS.Application.DTOs.Inventory;
using WMS.Application.Interfaces;
using WMS.Application.Messaging.Events;

namespace WMS.Infrastructure.Consumers;

public class InventoryChangedConsumer(
    INotificationService notificationService,
    IMqttService mqttService,
    ILogger<InventoryChangedConsumer> logger) : IConsumer<InventoryChangedEvent>
{
    public async Task Consume(ConsumeContext<InventoryChangedEvent> context)
    {
        var msg = context.Message;
        logger.LogInformation("消费库存变更事件 {EventType} 仓库={WarehouseId} 产品={ProductId}",
            msg.EventType, msg.Notification.WarehouseId, msg.Notification.ProductId);

        await notificationService.SendToAllAsync("InventoryChanged", msg.Notification);

        var payload = JsonSerializer.Serialize(msg.Notification);
        await mqttService.PublishAsync(
            $"wms/inventory/{msg.Notification.WarehouseId}/{msg.Notification.ProductId}",
            payload);
    }
}

public class LowStockAlertConsumer(ILogger<LowStockAlertConsumer> logger) : IConsumer<LowStockAlertEvent>
{
    public Task Consume(ConsumeContext<LowStockAlertEvent> context)
    {
        var msg = context.Message;
        if (msg.MinStock > 0 && msg.CurrentQuantity <= msg.MinStock)
        {
            logger.LogWarning(
                "低库存预警: 仓库={Warehouse} 产品={Sku} 当前={Current} 最低={Min}",
                msg.WarehouseName, msg.ProductSku, msg.CurrentQuantity, msg.MinStock);
        }
        return Task.CompletedTask;
    }
}

public class ProcessInboundOrderConsumer(
    SqlSugar.ISqlSugarClient db,
    WMS.Application.Interfaces.IInventoryService inventoryService,
    ILogger<ProcessInboundOrderConsumer> logger) : IConsumer<InboundOrderApprovedEvent>
{
    public async Task Consume(ConsumeContext<InboundOrderApprovedEvent> context)
    {
        var msg = context.Message;
        logger.LogInformation("处理入库单 {OrderNo}", msg.OrderNo);

        await db.Updateable<WMS.Domain.Entities.InboundOrder>()
            .SetColumns(o => new WMS.Domain.Entities.InboundOrder
            {
                Status = WMS.Domain.Enums.OrderStatus.Processing,
                UpdatedAt = DateTime.UtcNow
            })
            .Where(o => o.Id == msg.OrderId)
            .ExecuteCommandAsync();

        foreach (var line in msg.Lines)
        {
            await inventoryService.InboundAsync(new StockOperationRequest
            {
                WarehouseId = msg.WarehouseId,
                ProductId = line.ProductId,
                Quantity = line.Quantity,
                Remark = $"入库单 {msg.OrderNo}"
            }, msg.Operator, msg.OrderNo);

            await db.Updateable<WMS.Domain.Entities.InboundOrderLine>()
                .SetColumns(l => new WMS.Domain.Entities.InboundOrderLine
                {
                    ActualQuantity = line.Quantity,
                    UpdatedAt = DateTime.UtcNow
                })
                .Where(l => l.OrderId == msg.OrderId && l.ProductId == line.ProductId)
                .ExecuteCommandAsync();
        }

        await db.Updateable<WMS.Domain.Entities.InboundOrder>()
            .SetColumns(o => new WMS.Domain.Entities.InboundOrder
            {
                Status = WMS.Domain.Enums.OrderStatus.Completed,
                UpdatedAt = DateTime.UtcNow
            })
            .Where(o => o.Id == msg.OrderId)
            .ExecuteCommandAsync();

        logger.LogInformation("入库单 {OrderNo} 处理完成", msg.OrderNo);
    }
}

public class ProcessOutboundOrderConsumer(
    SqlSugar.ISqlSugarClient db,
    WMS.Application.Interfaces.IInventoryService inventoryService,
    ILogger<ProcessOutboundOrderConsumer> logger) : IConsumer<OutboundOrderApprovedEvent>
{
    public async Task Consume(ConsumeContext<OutboundOrderApprovedEvent> context)
    {
        var msg = context.Message;
        logger.LogInformation("处理出库单 {OrderNo}", msg.OrderNo);

        await db.Updateable<WMS.Domain.Entities.OutboundOrder>()
            .SetColumns(o => new WMS.Domain.Entities.OutboundOrder
            {
                Status = WMS.Domain.Enums.OrderStatus.Processing,
                UpdatedAt = DateTime.UtcNow
            })
            .Where(o => o.Id == msg.OrderId)
            .ExecuteCommandAsync();

        foreach (var line in msg.Lines)
        {
            await inventoryService.OutboundAsync(new StockOperationRequest
            {
                WarehouseId = msg.WarehouseId,
                ProductId = line.ProductId,
                Quantity = line.Quantity,
                Remark = $"出库单 {msg.OrderNo}"
            }, msg.Operator, msg.OrderNo);

            await db.Updateable<WMS.Domain.Entities.OutboundOrderLine>()
                .SetColumns(l => new WMS.Domain.Entities.OutboundOrderLine
                {
                    ActualQuantity = line.Quantity,
                    UpdatedAt = DateTime.UtcNow
                })
                .Where(l => l.OrderId == msg.OrderId && l.ProductId == line.ProductId)
                .ExecuteCommandAsync();
        }

        await db.Updateable<WMS.Domain.Entities.OutboundOrder>()
            .SetColumns(o => new WMS.Domain.Entities.OutboundOrder
            {
                Status = WMS.Domain.Enums.OrderStatus.Completed,
                UpdatedAt = DateTime.UtcNow
            })
            .Where(o => o.Id == msg.OrderId)
            .ExecuteCommandAsync();
    }
}

public class ProcessStockTransferConsumer(
    SqlSugar.ISqlSugarClient db,
    WMS.Application.Interfaces.IInventoryService inventoryService,
    ILogger<ProcessStockTransferConsumer> logger) : IConsumer<StockTransferApprovedEvent>
{
    public async Task Consume(ConsumeContext<StockTransferApprovedEvent> context)
    {
        var msg = context.Message;
        logger.LogInformation("处理调拨单 {OrderNo}", msg.OrderNo);

        await db.Updateable<WMS.Domain.Entities.StockTransfer>()
            .SetColumns(o => new WMS.Domain.Entities.StockTransfer
            {
                Status = WMS.Domain.Enums.OrderStatus.Processing,
                UpdatedAt = DateTime.UtcNow
            })
            .Where(o => o.Id == msg.OrderId)
            .ExecuteCommandAsync();

        foreach (var line in msg.Lines)
        {
            await inventoryService.OutboundAsync(new StockOperationRequest
            {
                WarehouseId = msg.FromWarehouseId,
                ProductId = line.ProductId,
                Quantity = line.Quantity,
                Remark = $"调拨出库 {msg.OrderNo}"
            }, msg.Operator, msg.OrderNo);

            await inventoryService.InboundAsync(new StockOperationRequest
            {
                WarehouseId = msg.ToWarehouseId,
                ProductId = line.ProductId,
                Quantity = line.Quantity,
                Remark = $"调拨入库 {msg.OrderNo}"
            }, msg.Operator, msg.OrderNo);

            await db.Updateable<WMS.Domain.Entities.StockTransferLine>()
                .SetColumns(l => new WMS.Domain.Entities.StockTransferLine
                {
                    ActualQuantity = line.Quantity,
                    UpdatedAt = DateTime.UtcNow
                })
                .Where(l => l.OrderId == msg.OrderId && l.ProductId == line.ProductId)
                .ExecuteCommandAsync();
        }

        await db.Updateable<WMS.Domain.Entities.StockTransfer>()
            .SetColumns(o => new WMS.Domain.Entities.StockTransfer
            {
                Status = WMS.Domain.Enums.OrderStatus.Completed,
                UpdatedAt = DateTime.UtcNow
            })
            .Where(o => o.Id == msg.OrderId)
            .ExecuteCommandAsync();
    }
}

public class ProcessStockCheckConsumer(
    SqlSugar.ISqlSugarClient db,
    WMS.Application.Interfaces.IInventoryService inventoryService,
    ILogger<ProcessStockCheckConsumer> logger) : IConsumer<StockCheckApprovedEvent>
{
    public async Task Consume(ConsumeContext<StockCheckApprovedEvent> context)
    {
        var msg = context.Message;
        logger.LogInformation("处理盘点单 {OrderNo}", msg.OrderNo);

        await db.Updateable<WMS.Domain.Entities.StockCheck>()
            .SetColumns(o => new WMS.Domain.Entities.StockCheck
            {
                Status = WMS.Domain.Enums.OrderStatus.Processing,
                UpdatedAt = DateTime.UtcNow
            })
            .Where(o => o.Id == msg.OrderId)
            .ExecuteCommandAsync();

        foreach (var line in msg.Lines)
        {
            await inventoryService.AdjustAsync(new StockOperationRequest
            {
                WarehouseId = msg.WarehouseId,
                ProductId = line.ProductId,
                Quantity = line.ActualQuantity,
                Remark = $"盘点调整 {msg.OrderNo}"
            }, msg.Operator, msg.OrderNo);
        }

        await db.Updateable<WMS.Domain.Entities.StockCheck>()
            .SetColumns(o => new WMS.Domain.Entities.StockCheck
            {
                Status = WMS.Domain.Enums.OrderStatus.Completed,
                UpdatedAt = DateTime.UtcNow
            })
            .Where(o => o.Id == msg.OrderId)
            .ExecuteCommandAsync();
    }
}
