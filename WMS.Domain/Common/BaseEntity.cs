namespace WMS.Domain.Common;

public abstract class BaseEntity
{
    [SqlSugar.SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
}
