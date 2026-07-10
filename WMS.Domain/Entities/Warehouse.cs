using SqlSugar;
using WMS.Domain.Common;

namespace WMS.Domain.Entities;

[SugarTable("warehouses")]
public class Warehouse : BaseEntity
{
    [SugarColumn(Length = 50, IsNullable = false)]
    public string Code { get; set; } = string.Empty;

    [SugarColumn(Length = 100, IsNullable = false)]
    public string Name { get; set; } = string.Empty;

    [SugarColumn(Length = 200, IsNullable = true)]
    public string? Address { get; set; }

    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
