using WMS.Domain.Enums;

namespace WMS.Application.DTOs.Orders;

public class OrderLineDto
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int PlannedQuantity { get; set; }
    public int ActualQuantity { get; set; }
}

public class StockCheckLineDto : OrderLineDto
{
    public int SystemQuantity { get; set; }
    public int DiffQuantity { get; set; }
}

public class InboundOrderDto
{
    public long Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public long WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public string? CreatedBy { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderLineDto> Lines { get; set; } = [];
}

public class OutboundOrderDto
{
    public long Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public long WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public string? CreatedBy { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderLineDto> Lines { get; set; } = [];
}

public class StockTransferDto
{
    public long Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public long FromWarehouseId { get; set; }
    public string FromWarehouseName { get; set; } = string.Empty;
    public long ToWarehouseId { get; set; }
    public string ToWarehouseName { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public string? CreatedBy { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderLineDto> Lines { get; set; } = [];
}

public class StockCheckDto
{
    public long Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public long WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public string? CreatedBy { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<StockCheckLineDto> Lines { get; set; } = [];
}

public class CreateOrderRequest
{
    public long WarehouseId { get; set; }
    public string? Remark { get; set; }
    public List<CreateOrderLineRequest> Lines { get; set; } = [];
}

public class CreateTransferRequest
{
    public long FromWarehouseId { get; set; }
    public long ToWarehouseId { get; set; }
    public string? Remark { get; set; }
    public List<CreateOrderLineRequest> Lines { get; set; } = [];
}

public class CreateStockCheckRequest
{
    public long WarehouseId { get; set; }
    public string? Remark { get; set; }
    public List<CreateStockCheckLineRequest> Lines { get; set; } = [];
}

public class CreateOrderLineRequest
{
    public long ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CreateStockCheckLineRequest
{
    public long ProductId { get; set; }
    public int ActualQuantity { get; set; }
}

public class RejectOrderRequest
{
    public string? Reason { get; set; }
}
