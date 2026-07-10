using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Application.Common;
using WMS.Application.DTOs.Inventory;
using WMS.Application.Interfaces;

namespace WMS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResult<PagedResult<InventoryDto>>>> GetPaged(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] long? warehouseId = null,
        [FromQuery] string? keyword = null)
    {
        var data = await inventoryService.GetPagedAsync(pageIndex, pageSize, warehouseId, keyword);
        return Ok(ApiResult<PagedResult<InventoryDto>>.Ok(data));
    }

    [HttpGet("transactions")]
    public async Task<ActionResult<ApiResult<PagedResult<InventoryTransactionDto>>>> GetTransactions(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] long? warehouseId = null)
    {
        var data = await inventoryService.GetTransactionsAsync(pageIndex, pageSize, warehouseId);
        return Ok(ApiResult<PagedResult<InventoryTransactionDto>>.Ok(data));
    }

    [HttpPost("inbound")]
    public async Task<ActionResult<ApiResult<InventoryDto>>> Inbound([FromBody] StockOperationRequest request) =>
        Ok(ApiResult<InventoryDto>.Ok(await inventoryService.InboundAsync(request, GetOperator()), "操作成功"));

    [HttpPost("outbound")]
    public async Task<ActionResult<ApiResult<InventoryDto>>> Outbound([FromBody] StockOperationRequest request) =>
        Ok(ApiResult<InventoryDto>.Ok(await inventoryService.OutboundAsync(request, GetOperator()), "操作成功"));

    [HttpPost("adjust")]
    public async Task<ActionResult<ApiResult<InventoryDto>>> Adjust([FromBody] StockOperationRequest request) =>
        Ok(ApiResult<InventoryDto>.Ok(await inventoryService.AdjustAsync(request, GetOperator()), "操作成功"));

    private string GetOperator() => User.FindFirstValue(ClaimTypes.Name) ?? "system";
}
