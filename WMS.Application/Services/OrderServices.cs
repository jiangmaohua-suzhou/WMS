using Microsoft.Extensions.Logging;
using SqlSugar;
using WMS.Application.Common;
using WMS.Application.DTOs.Inventory;
using WMS.Application.DTOs.Orders;
using WMS.Application.Exceptions;
using WMS.Application.Interfaces;
using WMS.Application.Messaging.Events;
using WMS.Domain.Entities;
using WMS.Domain.Enums;

namespace WMS.Application.Services;

public class InboundOrderService(
    ISqlSugarClient db,
    IEventBus eventBus,
    ICorrelationContext correlation,
    ILogger<InboundOrderService> logger) : IInboundOrderService
{
    public async Task<PagedResult<InboundOrderDto>> GetPagedAsync(int pageIndex, int pageSize, OrderStatus? status)
    {
        RefAsync<int> total = 0;
        var query = db.Queryable<InboundOrder, Warehouse>((o, w) => o.WarehouseId == w.Id)
            .Where((o, w) => !o.IsDeleted);

        if (status.HasValue)
            query = query.Where((o, w) => o.Status == status);

        var items = await query.OrderByDescending((o, w) => o.Id)
            .Select((o, w) => new InboundOrderDto
            {
                Id = o.Id,
                OrderNo = o.OrderNo,
                WarehouseId = w.Id,
                WarehouseName = w.Name,
                Status = o.Status,
                StatusName = o.Status.ToString(),
                Remark = o.Remark,
                CreatedBy = o.CreatedBy,
                ApprovedBy = o.ApprovedBy,
                ApprovedAt = o.ApprovedAt,
                CreatedAt = o.CreatedAt
            })
            .ToPageListAsync(pageIndex, pageSize, total);

        foreach (var item in items)
        {
            item.StatusName = OrderStatusHelper.GetName(item.Status);
            item.Lines = await GetLinesAsync(item.Id);
        }

        return new PagedResult<InboundOrderDto> { Items = items, Total = total, PageIndex = pageIndex, PageSize = pageSize };
    }

    public async Task<InboundOrderDto?> GetByIdAsync(long id)
    {
        var list = await GetPagedAsync(1, 1, null);
        var item = await db.Queryable<InboundOrder, Warehouse>((o, w) => o.WarehouseId == w.Id)
            .Where((o, w) => o.Id == id && !o.IsDeleted)
            .Select((o, w) => new InboundOrderDto
            {
                Id = o.Id,
                OrderNo = o.OrderNo,
                WarehouseId = w.Id,
                WarehouseName = w.Name,
                Status = o.Status,
                Remark = o.Remark,
                CreatedBy = o.CreatedBy,
                ApprovedBy = o.ApprovedBy,
                ApprovedAt = o.ApprovedAt,
                CreatedAt = o.CreatedAt
            })
            .FirstAsync();

        if (item is null) return null;
        item.StatusName = OrderStatusHelper.GetName(item.Status);
        item.Lines = await GetLinesAsync(id);
        return item;
    }

    public async Task<InboundOrderDto> CreateAsync(CreateOrderRequest request, string operatorName)
    {
        await ValidateWarehouseAsync(request.WarehouseId);
        await ValidateLinesAsync(request.Lines);

        var order = new InboundOrder
        {
            OrderNo = OrderNoGenerator.Next("IN"),
            WarehouseId = request.WarehouseId,
            Remark = request.Remark,
            CreatedBy = operatorName
        };
        order.Id = await db.Insertable(order).ExecuteReturnBigIdentityAsync();

        foreach (var line in request.Lines)
        {
            await db.Insertable(new InboundOrderLine
            {
                OrderId = order.Id,
                ProductId = line.ProductId,
                PlannedQuantity = line.Quantity
            }).ExecuteCommandAsync();
        }

        logger.LogInformation("创建入库单 {OrderNo}, 操作人 {Operator}", order.OrderNo, operatorName);
        return (await GetByIdAsync(order.Id))!;
    }

    public async Task<InboundOrderDto> SubmitAsync(long id, string operatorName)
    {
        var order = await GetOrderEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Draft);
        order.Status = OrderStatus.Submitted;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        await PublishStatusChangedAsync("Inbound", order, operatorName);
        logger.LogInformation("提交入库单 {OrderNo}", order.OrderNo);
        return (await GetByIdAsync(id))!;
    }

    public async Task<InboundOrderDto> ApproveAsync(long id, string operatorName)
    {
        var order = await GetOrderEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Submitted);
        order.Status = OrderStatus.Approved;
        order.ApprovedBy = operatorName;
        order.ApprovedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();

        var lines = await db.Queryable<InboundOrderLine>()
            .Where(l => l.OrderId == id && !l.IsDeleted).ToListAsync();

        await eventBus.PublishAsync(new InboundOrderApprovedEvent(
            order.Id, order.OrderNo, order.WarehouseId, operatorName,
            lines.Select(l => new OrderLineEventItem(l.ProductId, l.PlannedQuantity)).ToList(),
            correlation.CorrelationId));

        await PublishStatusChangedAsync("Inbound", order, operatorName);
        logger.LogInformation("审核通过入库单 {OrderNo}, 审核人 {Operator}", order.OrderNo, operatorName);
        return (await GetByIdAsync(id))!;
    }

    public async Task<InboundOrderDto> RejectAsync(long id, string operatorName, string? reason)
    {
        var order = await GetOrderEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Submitted);
        order.Status = OrderStatus.Rejected;
        order.Remark = string.IsNullOrWhiteSpace(reason) ? order.Remark : $"{order.Remark} | 驳回: {reason}";
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        await PublishStatusChangedAsync("Inbound", order, operatorName);
        return (await GetByIdAsync(id))!;
    }

    public async Task<InboundOrderDto> CancelAsync(long id, string operatorName)
    {
        var order = await GetOrderEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Draft, OrderStatus.Submitted);
        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        await PublishStatusChangedAsync("Inbound", order, operatorName);
        return (await GetByIdAsync(id))!;
    }

    private async Task<InboundOrder> GetOrderEntityAsync(long id) =>
        await db.Queryable<InboundOrder>().Where(o => o.Id == id && !o.IsDeleted).FirstAsync()
        ?? throw new NotFoundException("入库单不存在");

    private async Task<List<OrderLineDto>> GetLinesAsync(long orderId) =>
        await db.Queryable<InboundOrderLine, Product>((l, p) => l.ProductId == p.Id)
            .Where((l, p) => l.OrderId == orderId && !l.IsDeleted)
            .Select((l, p) => new OrderLineDto
            {
                Id = l.Id,
                ProductId = p.Id,
                ProductSku = p.Sku,
                ProductName = p.Name,
                PlannedQuantity = l.PlannedQuantity,
                ActualQuantity = l.ActualQuantity
            }).ToListAsync();

    private async Task PublishStatusChangedAsync(string orderType, InboundOrder order, string operatorName) =>
        await eventBus.PublishAsync(new OrderStatusChangedEvent(
            orderType, order.Id, order.OrderNo, order.Status, operatorName, correlation.CorrelationId));

    private static async Task ValidateWarehouseAsync(ISqlSugarClient db, long warehouseId)
    {
        var exists = await db.Queryable<Warehouse>()
            .AnyAsync(w => w.Id == warehouseId && !w.IsDeleted && w.IsActive);
        if (!exists) throw new BusinessException("仓库不存在或已禁用");
    }

    private Task ValidateWarehouseAsync(long warehouseId) => ValidateWarehouseAsync(db, warehouseId);

    private async Task ValidateLinesAsync(List<CreateOrderLineRequest> lines)
    {
        if (lines.Count == 0) throw new BusinessException("单据明细不能为空");
        foreach (var line in lines)
        {
            if (line.Quantity <= 0) throw new BusinessException("明细数量必须大于 0");
            var exists = await db.Queryable<Product>()
                .AnyAsync(p => p.Id == line.ProductId && !p.IsDeleted && p.IsActive);
            if (!exists) throw new BusinessException($"产品 {line.ProductId} 不存在或已禁用");
        }
    }
}

public class OutboundOrderService(
    ISqlSugarClient db,
    IEventBus eventBus,
    ICorrelationContext correlation,
    ILogger<OutboundOrderService> logger) : IOutboundOrderService
{
    public async Task<PagedResult<OutboundOrderDto>> GetPagedAsync(int pageIndex, int pageSize, OrderStatus? status)
    {
        RefAsync<int> total = 0;
        var query = db.Queryable<OutboundOrder, Warehouse>((o, w) => o.WarehouseId == w.Id)
            .Where((o, w) => !o.IsDeleted);
        if (status.HasValue) query = query.Where((o, w) => o.Status == status);

        var items = await query.OrderByDescending((o, w) => o.Id)
            .Select((o, w) => new OutboundOrderDto
            {
                Id = o.Id, OrderNo = o.OrderNo, WarehouseId = w.Id, WarehouseName = w.Name,
                Status = o.Status, Remark = o.Remark, CreatedBy = o.CreatedBy,
                ApprovedBy = o.ApprovedBy, ApprovedAt = o.ApprovedAt, CreatedAt = o.CreatedAt
            }).ToPageListAsync(pageIndex, pageSize, total);

        foreach (var item in items)
        {
            item.StatusName = OrderStatusHelper.GetName(item.Status);
            item.Lines = await GetLinesAsync(item.Id);
        }
        return new PagedResult<OutboundOrderDto> { Items = items, Total = total, PageIndex = pageIndex, PageSize = pageSize };
    }

    public async Task<OutboundOrderDto?> GetByIdAsync(long id)
    {
        var item = await db.Queryable<OutboundOrder, Warehouse>((o, w) => o.WarehouseId == w.Id)
            .Where((o, w) => o.Id == id && !o.IsDeleted)
            .Select((o, w) => new OutboundOrderDto
            {
                Id = o.Id, OrderNo = o.OrderNo, WarehouseId = w.Id, WarehouseName = w.Name,
                Status = o.Status, Remark = o.Remark, CreatedBy = o.CreatedBy,
                ApprovedBy = o.ApprovedBy, ApprovedAt = o.ApprovedAt, CreatedAt = o.CreatedAt
            }).FirstAsync();
        if (item is null) return null;
        item.StatusName = OrderStatusHelper.GetName(item.Status);
        item.Lines = await GetLinesAsync(id);
        return item;
    }

    public async Task<OutboundOrderDto> CreateAsync(CreateOrderRequest request, string operatorName)
    {
        await ValidateWarehouseAsync(request.WarehouseId);
        await ValidateLinesAsync(request.Lines);
        var order = new OutboundOrder
        {
            OrderNo = OrderNoGenerator.Next("OUT"), WarehouseId = request.WarehouseId,
            Remark = request.Remark, CreatedBy = operatorName
        };
        order.Id = await db.Insertable(order).ExecuteReturnBigIdentityAsync();
        foreach (var line in request.Lines)
            await db.Insertable(new OutboundOrderLine { OrderId = order.Id, ProductId = line.ProductId, PlannedQuantity = line.Quantity }).ExecuteCommandAsync();
        logger.LogInformation("创建出库单 {OrderNo}", order.OrderNo);
        return (await GetByIdAsync(order.Id))!;
    }

    public async Task<OutboundOrderDto> SubmitAsync(long id, string operatorName)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Draft);
        order.Status = OrderStatus.Submitted;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        await eventBus.PublishAsync(new OrderStatusChangedEvent("Outbound", order.Id, order.OrderNo, order.Status, operatorName, correlation.CorrelationId));
        return (await GetByIdAsync(id))!;
    }

    public async Task<OutboundOrderDto> ApproveAsync(long id, string operatorName)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Submitted);
        order.Status = OrderStatus.Approved;
        order.ApprovedBy = operatorName;
        order.ApprovedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        var lines = await db.Queryable<OutboundOrderLine>().Where(l => l.OrderId == id && !l.IsDeleted).ToListAsync();
        await eventBus.PublishAsync(new OutboundOrderApprovedEvent(order.Id, order.OrderNo, order.WarehouseId, operatorName,
            lines.Select(l => new OrderLineEventItem(l.ProductId, l.PlannedQuantity)).ToList(), correlation.CorrelationId));
        logger.LogInformation("审核通过出库单 {OrderNo}", order.OrderNo);
        return (await GetByIdAsync(id))!;
    }

    public async Task<OutboundOrderDto> RejectAsync(long id, string operatorName, string? reason)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Submitted);
        order.Status = OrderStatus.Rejected;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        return (await GetByIdAsync(id))!;
    }

    public async Task<OutboundOrderDto> CancelAsync(long id, string operatorName)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Draft, OrderStatus.Submitted);
        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        return (await GetByIdAsync(id))!;
    }

    private async Task<OutboundOrder> GetEntityAsync(long id) =>
        await db.Queryable<OutboundOrder>().Where(o => o.Id == id && !o.IsDeleted).FirstAsync()
        ?? throw new NotFoundException("出库单不存在");

    private async Task<List<OrderLineDto>> GetLinesAsync(long orderId) =>
        await db.Queryable<OutboundOrderLine, Product>((l, p) => l.ProductId == p.Id)
            .Where((l, p) => l.OrderId == orderId && !l.IsDeleted)
            .Select((l, p) => new OrderLineDto
            {
                Id = l.Id, ProductId = p.Id, ProductSku = p.Sku, ProductName = p.Name,
                PlannedQuantity = l.PlannedQuantity, ActualQuantity = l.ActualQuantity
            }).ToListAsync();

    private async Task ValidateWarehouseAsync(long warehouseId)
    {
        if (!await db.Queryable<Warehouse>().AnyAsync(w => w.Id == warehouseId && !w.IsDeleted && w.IsActive))
            throw new BusinessException("仓库不存在或已禁用");
    }

    private async Task ValidateLinesAsync(List<CreateOrderLineRequest> lines)
    {
        if (lines.Count == 0) throw new BusinessException("单据明细不能为空");
        foreach (var line in lines.Where(l => l.Quantity <= 0))
            throw new BusinessException("明细数量必须大于 0");
    }
}

public class StockTransferService(
    ISqlSugarClient db,
    IEventBus eventBus,
    ICorrelationContext correlation,
    ILogger<StockTransferService> logger) : IStockTransferService
{
    public async Task<PagedResult<StockTransferDto>> GetPagedAsync(int pageIndex, int pageSize, OrderStatus? status)
    {
        RefAsync<int> total = 0;
        var query = db.Queryable<StockTransfer>().Where(t => !t.IsDeleted);
        if (status.HasValue) query = query.Where(t => t.Status == status);
        var raw = await query.OrderByDescending(t => t.Id).ToPageListAsync(pageIndex, pageSize, total);
        var items = new List<StockTransferDto>();
        foreach (var t in raw) items.Add(await MapAsync(t));
        return new PagedResult<StockTransferDto> { Items = items, Total = total, PageIndex = pageIndex, PageSize = pageSize };
    }

    public async Task<StockTransferDto?> GetByIdAsync(long id)
    {
        var t = await db.Queryable<StockTransfer>().Where(x => x.Id == id && !x.IsDeleted).FirstAsync();
        return t is null ? null : await MapAsync(t);
    }

    public async Task<StockTransferDto> CreateAsync(CreateTransferRequest request, string operatorName)
    {
        if (request.FromWarehouseId == request.ToWarehouseId)
            throw new BusinessException("调出仓与调入仓不能相同");
        if (request.Lines.Count == 0) throw new BusinessException("调拨明细不能为空");

        var order = new StockTransfer
        {
            OrderNo = OrderNoGenerator.Next("TF"),
            FromWarehouseId = request.FromWarehouseId,
            ToWarehouseId = request.ToWarehouseId,
            Remark = request.Remark,
            CreatedBy = operatorName
        };
        order.Id = await db.Insertable(order).ExecuteReturnBigIdentityAsync();
        foreach (var line in request.Lines)
            await db.Insertable(new StockTransferLine { OrderId = order.Id, ProductId = line.ProductId, PlannedQuantity = line.Quantity }).ExecuteCommandAsync();
        logger.LogInformation("创建调拨单 {OrderNo}", order.OrderNo);
        return (await GetByIdAsync(order.Id))!;
    }

    public async Task<StockTransferDto> SubmitAsync(long id, string operatorName)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Draft);
        order.Status = OrderStatus.Submitted;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        return (await GetByIdAsync(id))!;
    }

    public async Task<StockTransferDto> ApproveAsync(long id, string operatorName)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Submitted);
        order.Status = OrderStatus.Approved;
        order.ApprovedBy = operatorName;
        order.ApprovedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        var lines = await db.Queryable<StockTransferLine>().Where(l => l.OrderId == id && !l.IsDeleted).ToListAsync();
        await eventBus.PublishAsync(new StockTransferApprovedEvent(order.Id, order.OrderNo, order.FromWarehouseId, order.ToWarehouseId, operatorName,
            lines.Select(l => new OrderLineEventItem(l.ProductId, l.PlannedQuantity)).ToList(), correlation.CorrelationId));
        logger.LogInformation("审核通过调拨单 {OrderNo}", order.OrderNo);
        return (await GetByIdAsync(id))!;
    }

    public async Task<StockTransferDto> RejectAsync(long id, string operatorName, string? reason)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Submitted);
        order.Status = OrderStatus.Rejected;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        return (await GetByIdAsync(id))!;
    }

    public async Task<StockTransferDto> CancelAsync(long id, string operatorName)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Draft, OrderStatus.Submitted);
        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        return (await GetByIdAsync(id))!;
    }

    private async Task<StockTransfer> GetEntityAsync(long id) =>
        await db.Queryable<StockTransfer>().Where(t => t.Id == id && !t.IsDeleted).FirstAsync()
        ?? throw new NotFoundException("调拨单不存在");

    private async Task<StockTransferDto> MapAsync(StockTransfer t)
    {
        var from = await db.Queryable<Warehouse>().Where(w => w.Id == t.FromWarehouseId).FirstAsync();
        var to = await db.Queryable<Warehouse>().Where(w => w.Id == t.ToWarehouseId).FirstAsync();
        var lines = await db.Queryable<StockTransferLine, Product>((l, p) => l.ProductId == p.Id)
            .Where((l, p) => l.OrderId == t.Id && !l.IsDeleted)
            .Select((l, p) => new OrderLineDto
            {
                Id = l.Id, ProductId = p.Id, ProductSku = p.Sku, ProductName = p.Name,
                PlannedQuantity = l.PlannedQuantity, ActualQuantity = l.ActualQuantity
            }).ToListAsync();
        return new StockTransferDto
        {
            Id = t.Id, OrderNo = t.OrderNo, FromWarehouseId = t.FromWarehouseId,
            FromWarehouseName = from?.Name ?? "", ToWarehouseId = t.ToWarehouseId,
            ToWarehouseName = to?.Name ?? "", Status = t.Status,
            StatusName = OrderStatusHelper.GetName(t.Status), Remark = t.Remark,
            CreatedBy = t.CreatedBy, ApprovedBy = t.ApprovedBy, ApprovedAt = t.ApprovedAt,
            CreatedAt = t.CreatedAt, Lines = lines
        };
    }
}

public class StockCheckService(
    ISqlSugarClient db,
    IEventBus eventBus,
    ICorrelationContext correlation,
    ILogger<StockCheckService> logger) : IStockCheckService
{
    public async Task<PagedResult<StockCheckDto>> GetPagedAsync(int pageIndex, int pageSize, OrderStatus? status)
    {
        RefAsync<int> total = 0;
        var query = db.Queryable<StockCheck, Warehouse>((o, w) => o.WarehouseId == w.Id).Where((o, w) => !o.IsDeleted);
        if (status.HasValue) query = query.Where((o, w) => o.Status == status);
        var items = await query.OrderByDescending((o, w) => o.Id)
            .Select((o, w) => new StockCheckDto
            {
                Id = o.Id, OrderNo = o.OrderNo, WarehouseId = w.Id, WarehouseName = w.Name,
                Status = o.Status, Remark = o.Remark, CreatedBy = o.CreatedBy,
                ApprovedBy = o.ApprovedBy, ApprovedAt = o.ApprovedAt, CreatedAt = o.CreatedAt
            }).ToPageListAsync(pageIndex, pageSize, total);
        foreach (var item in items)
        {
            item.StatusName = OrderStatusHelper.GetName(item.Status);
            item.Lines = await GetLinesAsync(item.Id);
        }
        return new PagedResult<StockCheckDto> { Items = items, Total = total, PageIndex = pageIndex, PageSize = pageSize };
    }

    public async Task<StockCheckDto?> GetByIdAsync(long id)
    {
        var item = await db.Queryable<StockCheck, Warehouse>((o, w) => o.WarehouseId == w.Id)
            .Where((o, w) => o.Id == id && !o.IsDeleted)
            .Select((o, w) => new StockCheckDto
            {
                Id = o.Id, OrderNo = o.OrderNo, WarehouseId = w.Id, WarehouseName = w.Name,
                Status = o.Status, Remark = o.Remark, CreatedBy = o.CreatedBy,
                ApprovedBy = o.ApprovedBy, ApprovedAt = o.ApprovedAt, CreatedAt = o.CreatedAt
            }).FirstAsync();
        if (item is null) return null;
        item.StatusName = OrderStatusHelper.GetName(item.Status);
        item.Lines = await GetLinesAsync(id);
        return item;
    }

    public async Task<StockCheckDto> CreateAsync(CreateStockCheckRequest request, string operatorName)
    {
        if (request.Lines.Count == 0) throw new BusinessException("盘点明细不能为空");
        var order = new StockCheck
        {
            OrderNo = OrderNoGenerator.Next("CHK"),
            WarehouseId = request.WarehouseId,
            Remark = request.Remark,
            CreatedBy = operatorName
        };
        order.Id = await db.Insertable(order).ExecuteReturnBigIdentityAsync();
        foreach (var line in request.Lines)
        {
            var inv = await db.Queryable<Inventory>()
                .Where(i => i.WarehouseId == request.WarehouseId && i.ProductId == line.ProductId && !i.IsDeleted)
                .FirstAsync();
            await db.Insertable(new StockCheckLine
            {
                OrderId = order.Id,
                ProductId = line.ProductId,
                SystemQuantity = inv?.Quantity ?? 0,
                ActualQuantity = line.ActualQuantity
            }).ExecuteCommandAsync();
        }
        logger.LogInformation("创建盘点单 {OrderNo}", order.OrderNo);
        return (await GetByIdAsync(order.Id))!;
    }

    public async Task<StockCheckDto> SubmitAsync(long id, string operatorName)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Draft);
        order.Status = OrderStatus.Submitted;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        return (await GetByIdAsync(id))!;
    }

    public async Task<StockCheckDto> ApproveAsync(long id, string operatorName)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Submitted);
        order.Status = OrderStatus.Approved;
        order.ApprovedBy = operatorName;
        order.ApprovedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        var lines = await db.Queryable<StockCheckLine>().Where(l => l.OrderId == id && !l.IsDeleted).ToListAsync();
        await eventBus.PublishAsync(new StockCheckApprovedEvent(order.Id, order.OrderNo, order.WarehouseId, operatorName,
            lines.Select(l => new StockCheckLineEventItem(l.ProductId, l.ActualQuantity)).ToList(), correlation.CorrelationId));
        logger.LogInformation("审核通过盘点单 {OrderNo}", order.OrderNo);
        return (await GetByIdAsync(id))!;
    }

    public async Task<StockCheckDto> RejectAsync(long id, string operatorName, string? reason)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Submitted);
        order.Status = OrderStatus.Rejected;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        return (await GetByIdAsync(id))!;
    }

    public async Task<StockCheckDto> CancelAsync(long id, string operatorName)
    {
        var order = await GetEntityAsync(id);
        OrderStatusHelper.EnsureStatus(order.Status, OrderStatus.Draft, OrderStatus.Submitted);
        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(order).ExecuteCommandAsync();
        return (await GetByIdAsync(id))!;
    }

    private async Task<StockCheck> GetEntityAsync(long id) =>
        await db.Queryable<StockCheck>().Where(o => o.Id == id && !o.IsDeleted).FirstAsync()
        ?? throw new NotFoundException("盘点单不存在");

    private async Task<List<StockCheckLineDto>> GetLinesAsync(long orderId) =>
        await db.Queryable<StockCheckLine, Product>((l, p) => l.ProductId == p.Id)
            .Where((l, p) => l.OrderId == orderId && !l.IsDeleted)
            .Select((l, p) => new StockCheckLineDto
            {
                Id = l.Id, ProductId = p.Id, ProductSku = p.Sku, ProductName = p.Name,
                SystemQuantity = l.SystemQuantity, ActualQuantity = l.ActualQuantity,
                DiffQuantity = l.ActualQuantity - l.SystemQuantity,
                PlannedQuantity = l.SystemQuantity
            }).ToListAsync();
}
