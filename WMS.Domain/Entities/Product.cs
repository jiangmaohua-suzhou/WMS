using SqlSugar;
using WMS.Domain.Common;

namespace WMS.Domain.Entities;

[SugarTable("products")]
public class Product : BaseEntity
{
    [SugarColumn(Length = 50, IsNullable = false)]
    public string Sku { get; set; } = string.Empty;

    [SugarColumn(Length = 100, IsNullable = false)]
    public string Name { get; set; } = string.Empty;

    [SugarColumn(Length = 50, IsNullable = true)]
    public string? Unit { get; set; }

    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Description { get; set; }

    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;
}
