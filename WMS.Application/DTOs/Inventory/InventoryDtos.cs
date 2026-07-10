using WMS.Domain.Enums;

namespace WMS.Application.DTOs.Inventory;

public class InventoryDto
{
    public long Id { get; set; }
    public long WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public long ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int MinStock { get; set; }
    public int MaxStock { get; set; }
    public bool IsLowStock { get; set; }
}

public class InventoryTransactionDto
{
    public long Id { get; set; }
    public long WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public long ProductId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public InventoryTransactionType Type { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int BeforeQuantity { get; set; }
    public int AfterQuantity { get; set; }
    public string? Remark { get; set; }
    public string? Operator { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StockOperationRequest
{
    public long WarehouseId { get; set; }
    public long ProductId { get; set; }
    public int Quantity { get; set; }
    public string? Remark { get; set; }
}

public class InventoryNotification
{
    public string EventType { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public long WarehouseId { get; set; }
    public long ProductId { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }
    public bool IsLowStock { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
