using Microsoft.Extensions.Logging;
using WMS.Application.Common;
using WMS.Application.DTOs.Auth;
using WMS.Application.DTOs.Inventory;
using WMS.Application.DTOs.Product;
using WMS.Application.DTOs.Warehouse;
using WMS.Application.Exceptions;
using WMS.Application.Interfaces;
using WMS.Application.Messaging.Events;
using WMS.Domain.Entities;
using WMS.Domain.Enums;
using SqlSugar;

namespace WMS.Application.Services;

public class AuthService(ISqlSugarClient db) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await db.Queryable<User>()
            .Where(u => u.Username == request.Username && !u.IsDeleted && u.IsActive)
            .FirstAsync();

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new BusinessException("用户名或密码错误");

        return new LoginResponse
        {
            Token = string.Empty,
            Username = user.Username,
            DisplayName = user.DisplayName ?? user.Username,
            Role = user.Role
        };
    }

    public async Task<UserDto> RegisterAsync(RegisterRequest request)
    {
        var exists = await db.Queryable<User>()
            .AnyAsync(u => u.Username == request.Username && !u.IsDeleted);
        if (exists)
            throw new BusinessException("用户名已存在");

        var user = new User
        {
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            DisplayName = request.DisplayName ?? request.Username,
            Role = "Operator"
        };

        user.Id = await db.Insertable(user).ExecuteReturnBigIdentityAsync();
        return MapUser(user);
    }

    public async Task<UserDto?> GetCurrentUserAsync(string username)
    {
        var user = await db.Queryable<User>()
            .Where(u => u.Username == username && !u.IsDeleted)
            .FirstAsync();
        return user is null ? null : MapUser(user);
    }

    private static UserDto MapUser(User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        DisplayName = user.DisplayName ?? user.Username,
        Role = user.Role,
        IsActive = user.IsActive
    };
}

public class WarehouseService(ISqlSugarClient db) : IWarehouseService
{
    public async Task<List<WarehouseDto>> GetAllAsync()
    {
        return await db.Queryable<Warehouse>()
            .Where(w => !w.IsDeleted)
            .OrderBy(w => w.Code)
            .Select(w => new WarehouseDto
            {
                Id = w.Id,
                Code = w.Code,
                Name = w.Name,
                Address = w.Address,
                Description = w.Description,
                IsActive = w.IsActive
            })
            .ToListAsync();
    }

    public async Task<WarehouseDto?> GetByIdAsync(long id)
    {
        var w = await db.Queryable<Warehouse>().Where(x => x.Id == id && !x.IsDeleted).FirstAsync();
        return w is null ? null : Map(w);
    }

    public async Task<WarehouseDto> CreateAsync(CreateWarehouseRequest request)
    {
        var exists = await db.Queryable<Warehouse>()
            .AnyAsync(w => w.Code == request.Code && !w.IsDeleted);
        if (exists)
            throw new BusinessException("仓库编码已存在");

        var entity = new Warehouse
        {
            Code = request.Code,
            Name = request.Name,
            Address = request.Address,
            Description = request.Description
        };
        entity.Id = await db.Insertable(entity).ExecuteReturnBigIdentityAsync();
        return Map(entity);
    }

    public async Task<WarehouseDto?> UpdateAsync(long id, UpdateWarehouseRequest request)
    {
        var entity = await db.Queryable<Warehouse>().Where(w => w.Id == id && !w.IsDeleted).FirstAsync();
        if (entity is null) return null;

        entity.Name = request.Name;
        entity.Address = request.Address;
        entity.Description = request.Description;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(entity).ExecuteCommandAsync();
        return Map(entity);
    }

    public async Task<bool> DeleteAsync(long id)
    {
        return await db.Updateable<Warehouse>()
            .SetColumns(w => new Warehouse { IsDeleted = true, UpdatedAt = DateTime.UtcNow })
            .Where(w => w.Id == id)
            .ExecuteCommandHasChangeAsync();
    }

    private static WarehouseDto Map(Warehouse w) => new()
    {
        Id = w.Id,
        Code = w.Code,
        Name = w.Name,
        Address = w.Address,
        Description = w.Description,
        IsActive = w.IsActive
    };
}

public class ProductService(ISqlSugarClient db) : IProductService
{
    public async Task<PagedResult<ProductDto>> GetPagedAsync(int pageIndex, int pageSize, string? keyword)
    {
        RefAsync<int> total = 0;
        var query = db.Queryable<Product>().Where(p => !p.IsDeleted);
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(p => p.Sku.Contains(keyword) || p.Name.Contains(keyword));

        var items = await query.OrderByDescending(p => p.Id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                Unit = p.Unit,
                Description = p.Description,
                Price = p.Price,
                IsActive = p.IsActive
            })
            .ToPageListAsync(pageIndex, pageSize, total);

        return new PagedResult<ProductDto> { Items = items, Total = total, PageIndex = pageIndex, PageSize = pageSize };
    }

    public async Task<ProductDto?> GetByIdAsync(long id)
    {
        var p = await db.Queryable<Product>().Where(x => x.Id == id && !x.IsDeleted).FirstAsync();
        return p is null ? null : Map(p);
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request)
    {
        var exists = await db.Queryable<Product>().AnyAsync(p => p.Sku == request.Sku && !p.IsDeleted);
        if (exists)
            throw new BusinessException("SKU 已存在");

        var entity = new Product
        {
            Sku = request.Sku,
            Name = request.Name,
            Unit = request.Unit,
            Description = request.Description,
            Price = request.Price
        };
        entity.Id = await db.Insertable(entity).ExecuteReturnBigIdentityAsync();
        return Map(entity);
    }

    public async Task<ProductDto?> UpdateAsync(long id, UpdateProductRequest request)
    {
        var entity = await db.Queryable<Product>().Where(p => p.Id == id && !p.IsDeleted).FirstAsync();
        if (entity is null) return null;

        entity.Name = request.Name;
        entity.Unit = request.Unit;
        entity.Description = request.Description;
        entity.Price = request.Price;
        entity.IsActive = request.IsActive;
        entity.UpdatedAt = DateTime.UtcNow;
        await db.Updateable(entity).ExecuteCommandAsync();
        return Map(entity);
    }

    public async Task<bool> DeleteAsync(long id)
    {
        return await db.Updateable<Product>()
            .SetColumns(p => new Product { IsDeleted = true, UpdatedAt = DateTime.UtcNow })
            .Where(p => p.Id == id)
            .ExecuteCommandHasChangeAsync();
    }

    private static ProductDto Map(Product p) => new()
    {
        Id = p.Id,
        Sku = p.Sku,
        Name = p.Name,
        Unit = p.Unit,
        Description = p.Description,
        Price = p.Price,
        IsActive = p.IsActive
    };
}

public class InventoryService(
    ISqlSugarClient db,
    IEventBus eventBus,
    ICorrelationContext correlation,
    Microsoft.Extensions.Logging.ILogger<InventoryService> logger) : IInventoryService
{
    public async Task<PagedResult<InventoryDto>> GetPagedAsync(int pageIndex, int pageSize, long? warehouseId, string? keyword)
    {
        RefAsync<int> total = 0;
        var query = db.Queryable<Inventory, Warehouse, Product>((i, w, p) => new JoinQueryInfos(
                JoinType.Inner, i.WarehouseId == w.Id,
                JoinType.Inner, i.ProductId == p.Id))
            .Where((i, w, p) => !i.IsDeleted && !w.IsDeleted && !p.IsDeleted);

        if (warehouseId.HasValue)
            query = query.Where((i, w, p) => i.WarehouseId == warehouseId);

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where((i, w, p) => p.Sku.Contains(keyword) || p.Name.Contains(keyword));

        var items = await query.OrderByDescending((i, w, p) => i.Id)
            .Select((i, w, p) => new InventoryDto
            {
                Id = i.Id,
                WarehouseId = w.Id,
                WarehouseName = w.Name,
                ProductId = p.Id,
                ProductSku = p.Sku,
                ProductName = p.Name,
                Quantity = i.Quantity,
                MinStock = i.MinStock,
                MaxStock = i.MaxStock,
                IsLowStock = i.Quantity <= i.MinStock
            })
            .ToPageListAsync(pageIndex, pageSize, total);

        return new PagedResult<InventoryDto> { Items = items, Total = total, PageIndex = pageIndex, PageSize = pageSize };
    }

    public async Task<PagedResult<InventoryTransactionDto>> GetTransactionsAsync(int pageIndex, int pageSize, long? warehouseId)
    {
        RefAsync<int> total = 0;
        var query = db.Queryable<InventoryTransaction, Warehouse, Product>((t, w, p) => new JoinQueryInfos(
                JoinType.Inner, t.WarehouseId == w.Id,
                JoinType.Inner, t.ProductId == p.Id))
            .Where((t, w, p) => !t.IsDeleted);

        if (warehouseId.HasValue)
            query = query.Where((t, w, p) => t.WarehouseId == warehouseId);

        var items = await query.OrderByDescending((t, w, p) => t.Id)
            .Select((t, w, p) => new InventoryTransactionDto
            {
                Id = t.Id,
                WarehouseId = w.Id,
                WarehouseName = w.Name,
                ProductId = p.Id,
                ProductSku = p.Sku,
                ProductName = p.Name,
                Type = t.Type,
                TypeName = t.Type.ToString(),
                Quantity = t.Quantity,
                BeforeQuantity = t.BeforeQuantity,
                AfterQuantity = t.AfterQuantity,
                Remark = t.Remark,
                Operator = t.Operator,
                CreatedAt = t.CreatedAt
            })
            .ToPageListAsync(pageIndex, pageSize, total);

        return new PagedResult<InventoryTransactionDto> { Items = items, Total = total, PageIndex = pageIndex, PageSize = pageSize };
    }

    public Task<InventoryDto> InboundAsync(StockOperationRequest request, string operatorName, string? sourceOrderNo = null) =>
        ChangeStockAsync(request, operatorName, InventoryTransactionType.Inbound, request.Quantity, sourceOrderNo: sourceOrderNo);

    public Task<InventoryDto> OutboundAsync(StockOperationRequest request, string operatorName, string? sourceOrderNo = null) =>
        ChangeStockAsync(request, operatorName, InventoryTransactionType.Outbound, -request.Quantity, sourceOrderNo: sourceOrderNo);

    public Task<InventoryDto> AdjustAsync(StockOperationRequest request, string operatorName, string? sourceOrderNo = null) =>
        ChangeStockAsync(request, operatorName, InventoryTransactionType.Adjust, request.Quantity, isAdjust: true, sourceOrderNo: sourceOrderNo);

    private async Task<InventoryDto> ChangeStockAsync(
        StockOperationRequest request,
        string operatorName,
        InventoryTransactionType type,
        int delta,
        bool isAdjust = false,
        string? sourceOrderNo = null)
    {
        if (request.Quantity <= 0 && !isAdjust)
            throw new BusinessException("数量必须大于 0");

        var warehouse = await db.Queryable<Warehouse>()
            .Where(w => w.Id == request.WarehouseId && !w.IsDeleted && w.IsActive)
            .FirstAsync() ?? throw new BusinessException("仓库不存在或已禁用");

        var product = await db.Queryable<Product>()
            .Where(p => p.Id == request.ProductId && !p.IsDeleted && p.IsActive)
            .FirstAsync() ?? throw new BusinessException("产品不存在或已禁用");

        try
        {
            await db.Ado.BeginTranAsync();

            var inventory = await db.Queryable<Inventory>()
                .Where(i => i.WarehouseId == request.WarehouseId && i.ProductId == request.ProductId && !i.IsDeleted)
                .FirstAsync();

            var beforeQty = inventory?.Quantity ?? 0;
            var afterQty = isAdjust ? request.Quantity : beforeQty + delta;

            if (afterQty < 0)
                throw new BusinessException("库存不足");

            if (inventory is null)
            {
                inventory = new Inventory
                {
                    WarehouseId = request.WarehouseId,
                    ProductId = request.ProductId,
                    Quantity = afterQty
                };
                inventory.Id = await db.Insertable(inventory).ExecuteReturnBigIdentityAsync();
            }
            else
            {
                inventory.Quantity = afterQty;
                inventory.UpdatedAt = DateTime.UtcNow;
                await db.Updateable(inventory).ExecuteCommandAsync();
            }

            var transaction = new InventoryTransaction
            {
                WarehouseId = request.WarehouseId,
                ProductId = request.ProductId,
                Type = type,
                Quantity = isAdjust ? Math.Abs(afterQty - beforeQty) : request.Quantity,
                BeforeQuantity = beforeQty,
                AfterQuantity = afterQty,
                Remark = string.IsNullOrEmpty(sourceOrderNo) ? request.Remark : $"[{sourceOrderNo}] {request.Remark}".Trim(),
                Operator = operatorName
            };
            await db.Insertable(transaction).ExecuteCommandAsync();
            await db.Ado.CommitTranAsync();

            var dto = new InventoryDto
            {
                Id = inventory.Id,
                WarehouseId = warehouse.Id,
                WarehouseName = warehouse.Name,
                ProductId = product.Id,
                ProductSku = product.Sku,
                ProductName = product.Name,
                Quantity = inventory.Quantity,
                MinStock = inventory.MinStock,
                MaxStock = inventory.MaxStock,
                IsLowStock = inventory.Quantity <= inventory.MinStock
            };

            var notification = new InventoryNotification
            {
                EventType = type.ToString(),
                Message = $"{warehouse.Name} - {product.Name} 库存变更为 {afterQty}",
                WarehouseId = warehouse.Id,
                ProductId = product.Id,
                Quantity = afterQty,
                MinStock = inventory.MinStock,
                IsLowStock = inventory.Quantity <= inventory.MinStock
            };

            await eventBus.PublishAsync(new InventoryChangedEvent(
                type.ToString(), notification, correlation.CorrelationId));

            if (notification.IsLowStock)
            {
                await eventBus.PublishAsync(new LowStockAlertEvent(
                    warehouse.Id, warehouse.Name, product.Id, product.Sku, product.Name,
                    afterQty, inventory.MinStock, correlation.CorrelationId));
            }

            logger.LogInformation(
                "库存变更 {Type} 仓库={Warehouse} 产品={Product} 数量={Qty} 关联单号={OrderNo}",
                type, warehouse.Code, product.Sku, afterQty, sourceOrderNo ?? "-");

            return dto;
        }
        catch
        {
            await db.Ado.RollbackTranAsync();
            throw;
        }
    }
}
