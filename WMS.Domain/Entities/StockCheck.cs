using SqlSugar;
using WMS.Domain.Common;
using WMS.Domain.Enums;

namespace WMS.Domain.Entities;

[SugarTable("stock_checks")]
public class StockCheck : BaseEntity
{
    [SugarColumn(Length = 30, IsNullable = false)]
    public string OrderNo { get; set; } = string.Empty;

    public long WarehouseId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Draft;

    [SugarColumn(Length = 200, IsNullable = true)]
    public string? Remark { get; set; }

    [SugarColumn(Length = 50, IsNullable = true)]
    public string? CreatedBy { get; set; }

    [SugarColumn(Length = 50, IsNullable = true)]
    public string? ApprovedBy { get; set; }

    public DateTime? ApprovedAt { get; set; }
}

[SugarTable("stock_check_lines")]
public class StockCheckLine : BaseEntity
{
    public long OrderId { get; set; }
    public long ProductId { get; set; }
    public int SystemQuantity { get; set; }
    public int ActualQuantity { get; set; }
    public int DiffQuantity => ActualQuantity - SystemQuantity;
}
