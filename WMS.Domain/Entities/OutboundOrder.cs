using SqlSugar;
using WMS.Domain.Common;
using WMS.Domain.Enums;

namespace WMS.Domain.Entities;

[SugarTable("outbound_orders")]
public class OutboundOrder : BaseEntity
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

[SugarTable("outbound_order_lines")]
public class OutboundOrderLine : BaseEntity
{
    public long OrderId { get; set; }
    public long ProductId { get; set; }
    public int PlannedQuantity { get; set; }
    public int ActualQuantity { get; set; }
}
