using Microsoft.Extensions.DependencyInjection;
using SqlSugar;
using WMS.Domain.Entities;

namespace WMS.Infrastructure.Persistence;

public static class SqlSugarSetup
{
    public static IServiceCollection AddSqlSugar(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton<ISqlSugarClient>(_ =>
        {
            var db = new SqlSugarScope(new ConnectionConfig
            {
                ConnectionString = connectionString,
                DbType = DbType.Sqlite,
                IsAutoCloseConnection = true,
                InitKeyType = InitKeyType.Attribute
            });

            db.CodeFirst.InitTables(
                typeof(User),
                typeof(Warehouse),
                typeof(Product),
                typeof(Inventory),
                typeof(InventoryTransaction),
                typeof(InboundOrder),
                typeof(InboundOrderLine),
                typeof(OutboundOrder),
                typeof(OutboundOrderLine),
                typeof(StockTransfer),
                typeof(StockTransferLine),
                typeof(StockCheck),
                typeof(StockCheckLine));

            SeedData(db);
            return db;
        });

        return services;
    }

    private static void SeedData(ISqlSugarClient db)
    {
        if (!db.Queryable<User>().Any())
        {
            db.Insertable(new User
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                DisplayName = "系统管理员",
                Role = "Admin"
            }).ExecuteCommand();

            db.Insertable(new User
            {
                Username = "operator",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                DisplayName = "仓库操作员",
                Role = "Operator"
            }).ExecuteCommand();
        }

        if (!db.Queryable<Warehouse>().Any())
        {
            db.Insertable(new List<Warehouse>
            {
                new() { Code = "WH001", Name = "主仓库", Address = "上海市浦东新区", Description = "默认主仓" },
                new() { Code = "WH002", Name = "备用仓", Address = "上海市嘉定区", Description = "备用仓库" }
            }).ExecuteCommand();
        }

        if (!db.Queryable<Product>().Any())
        {
            db.Insertable(new List<Product>
            {
                new() { Sku = "SKU-001", Name = "工业螺丝 M6", Unit = "盒", Price = 25.5m, Description = "不锈钢螺丝" },
                new() { Sku = "SKU-002", Name = "包装纸箱", Unit = "个", Price = 3.2m, Description = "40x30x20cm" },
                new() { Sku = "SKU-003", Name = "标签纸", Unit = "卷", Price = 18m, Description = "热敏标签纸" }
            }).ExecuteCommand();
        }
    }
}
