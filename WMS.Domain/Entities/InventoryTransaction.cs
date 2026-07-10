using SqlSugar;
using WMS.Domain.Common;
using WMS.Domain.Enums;

namespace WMS.Domain.Entities;

[SugarTable("inventory_transactions")]
public class InventoryTransaction : BaseEntity
{
    public long WarehouseId { get; set; }
    public long ProductId { get; set; }
    public InventoryTransactionType Type { get; set; }
    public int Quantity { get; set; }
    public int BeforeQuantity { get; set; }
    public int AfterQuantity { get; set; }

    [SugarColumn(Length = 200, IsNullable = true)]
    public string? Remark { get; set; }

    [SugarColumn(Length = 50, IsNullable = true)]
    public string? Operator { get; set; }
}
