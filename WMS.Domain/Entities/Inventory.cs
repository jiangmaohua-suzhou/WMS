using SqlSugar;
using WMS.Domain.Common;

namespace WMS.Domain.Entities;

[SugarTable("inventories")]
public class Inventory : BaseEntity
{
    public long WarehouseId { get; set; }
    public long ProductId { get; set; }
    public int Quantity { get; set; }
    public int MinStock { get; set; }
    public int MaxStock { get; set; } = 9999;
}
