using SqlSugar;
using WMS.Domain.Common;

namespace WMS.Domain.Entities;

[SugarTable("users")]
public class User : BaseEntity
{
    [SugarColumn(Length = 50, IsNullable = false)]
    public string Username { get; set; } = string.Empty;

    [SugarColumn(Length = 200, IsNullable = false)]
    public string PasswordHash { get; set; } = string.Empty;

    [SugarColumn(Length = 100, IsNullable = true)]
    public string? DisplayName { get; set; }

    [SugarColumn(Length = 20, IsNullable = false)]
    public string Role { get; set; } = "Operator";

    public bool IsActive { get; set; } = true;
}
