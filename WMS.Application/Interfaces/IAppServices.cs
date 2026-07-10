using WMS.Application.DTOs.Auth;
using WMS.Application.DTOs.Inventory;
using WMS.Application.DTOs.Orders;
using WMS.Application.DTOs.Product;
using WMS.Application.DTOs.Warehouse;
using WMS.Application.Common;
using WMS.Domain.Enums;

namespace WMS.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<UserDto> RegisterAsync(RegisterRequest request);
    Task<UserDto?> GetCurrentUserAsync(string username);
}

public interface IWarehouseService
{
    Task<List<WarehouseDto>> GetAllAsync();
    Task<WarehouseDto?> GetByIdAsync(long id);
    Task<WarehouseDto> CreateAsync(CreateWarehouseRequest request);
    Task<WarehouseDto?> UpdateAsync(long id, UpdateWarehouseRequest request);
    Task<bool> DeleteAsync(long id);
}

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetPagedAsync(int pageIndex, int pageSize, string? keyword);
    Task<ProductDto?> GetByIdAsync(long id);
    Task<ProductDto> CreateAsync(CreateProductRequest request);
    Task<ProductDto?> UpdateAsync(long id, UpdateProductRequest request);
    Task<bool> DeleteAsync(long id);
}

public interface IInventoryService
{
    Task<PagedResult<InventoryDto>> GetPagedAsync(int pageIndex, int pageSize, long? warehouseId, string? keyword);
    Task<PagedResult<InventoryTransactionDto>> GetTransactionsAsync(int pageIndex, int pageSize, long? warehouseId);
    Task<InventoryDto> InboundAsync(StockOperationRequest request, string operatorName, string? sourceOrderNo = null);
    Task<InventoryDto> OutboundAsync(StockOperationRequest request, string operatorName, string? sourceOrderNo = null);
    Task<InventoryDto> AdjustAsync(StockOperationRequest request, string operatorName, string? sourceOrderNo = null);
}

public interface IInboundOrderService
{
    Task<PagedResult<InboundOrderDto>> GetPagedAsync(int pageIndex, int pageSize, OrderStatus? status);
    Task<InboundOrderDto?> GetByIdAsync(long id);
    Task<InboundOrderDto> CreateAsync(CreateOrderRequest request, string operatorName);
    Task<InboundOrderDto> SubmitAsync(long id, string operatorName);
    Task<InboundOrderDto> ApproveAsync(long id, string operatorName);
    Task<InboundOrderDto> RejectAsync(long id, string operatorName, string? reason);
    Task<InboundOrderDto> CancelAsync(long id, string operatorName);
}

public interface IOutboundOrderService
{
    Task<PagedResult<OutboundOrderDto>> GetPagedAsync(int pageIndex, int pageSize, OrderStatus? status);
    Task<OutboundOrderDto?> GetByIdAsync(long id);
    Task<OutboundOrderDto> CreateAsync(CreateOrderRequest request, string operatorName);
    Task<OutboundOrderDto> SubmitAsync(long id, string operatorName);
    Task<OutboundOrderDto> ApproveAsync(long id, string operatorName);
    Task<OutboundOrderDto> RejectAsync(long id, string operatorName, string? reason);
    Task<OutboundOrderDto> CancelAsync(long id, string operatorName);
}

public interface IStockTransferService
{
    Task<PagedResult<StockTransferDto>> GetPagedAsync(int pageIndex, int pageSize, OrderStatus? status);
    Task<StockTransferDto?> GetByIdAsync(long id);
    Task<StockTransferDto> CreateAsync(CreateTransferRequest request, string operatorName);
    Task<StockTransferDto> SubmitAsync(long id, string operatorName);
    Task<StockTransferDto> ApproveAsync(long id, string operatorName);
    Task<StockTransferDto> RejectAsync(long id, string operatorName, string? reason);
    Task<StockTransferDto> CancelAsync(long id, string operatorName);
}

public interface IStockCheckService
{
    Task<PagedResult<StockCheckDto>> GetPagedAsync(int pageIndex, int pageSize, OrderStatus? status);
    Task<StockCheckDto?> GetByIdAsync(long id);
    Task<StockCheckDto> CreateAsync(CreateStockCheckRequest request, string operatorName);
    Task<StockCheckDto> SubmitAsync(long id, string operatorName);
    Task<StockCheckDto> ApproveAsync(long id, string operatorName);
    Task<StockCheckDto> RejectAsync(long id, string operatorName, string? reason);
    Task<StockCheckDto> CancelAsync(long id, string operatorName);
}
