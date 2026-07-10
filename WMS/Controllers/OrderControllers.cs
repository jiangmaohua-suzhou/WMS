using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Application.Common;
using WMS.Application.DTOs.Orders;
using WMS.Application.Interfaces;
using WMS.Domain.Enums;

namespace WMS.Controllers;

[ApiController]
[Route("api/inbound-orders")]
[Authorize]
public class InboundOrdersController(IInboundOrderService service) : OrderControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResult<PagedResult<InboundOrderDto>>>> GetPaged(
        [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] OrderStatus? status = null) =>
        Ok(ApiResult<PagedResult<InboundOrderDto>>.Ok(await service.GetPagedAsync(pageIndex, pageSize, status)));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ApiResult<InboundOrderDto>>> GetById(long id)
    {
        var data = await service.GetByIdAsync(id);
        return data is null ? NotFound(ApiResult<InboundOrderDto>.Fail("入库单不存在", 404)) : Ok(ApiResult<InboundOrderDto>.Ok(data));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResult<InboundOrderDto>>> Create([FromBody] CreateOrderRequest request) =>
        Ok(ApiResult<InboundOrderDto>.Ok(await service.CreateAsync(request, GetOperator()), "创建成功"));

    [HttpPost("{id:long}/submit")]
    public async Task<ActionResult<ApiResult<InboundOrderDto>>> Submit(long id) =>
        Ok(ApiResult<InboundOrderDto>.Ok(await service.SubmitAsync(id, GetOperator()), "提交成功"));

    [HttpPost("{id:long}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<InboundOrderDto>>> Approve(long id) =>
        Ok(ApiResult<InboundOrderDto>.Ok(await service.ApproveAsync(id, GetOperator()), "审核通过"));

    [HttpPost("{id:long}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<InboundOrderDto>>> Reject(long id, [FromBody] RejectOrderRequest? request) =>
        Ok(ApiResult<InboundOrderDto>.Ok(await service.RejectAsync(id, GetOperator(), request?.Reason), "已驳回"));

    [HttpPost("{id:long}/cancel")]
    public async Task<ActionResult<ApiResult<InboundOrderDto>>> Cancel(long id) =>
        Ok(ApiResult<InboundOrderDto>.Ok(await service.CancelAsync(id, GetOperator()), "已取消"));
}

[ApiController]
[Route("api/outbound-orders")]
[Authorize]
public class OutboundOrdersController(IOutboundOrderService service) : OrderControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResult<PagedResult<OutboundOrderDto>>>> GetPaged(
        [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] OrderStatus? status = null) =>
        Ok(ApiResult<PagedResult<OutboundOrderDto>>.Ok(await service.GetPagedAsync(pageIndex, pageSize, status)));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ApiResult<OutboundOrderDto>>> GetById(long id)
    {
        var data = await service.GetByIdAsync(id);
        return data is null ? NotFound(ApiResult<OutboundOrderDto>.Fail("出库单不存在", 404)) : Ok(ApiResult<OutboundOrderDto>.Ok(data));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResult<OutboundOrderDto>>> Create([FromBody] CreateOrderRequest request) =>
        Ok(ApiResult<OutboundOrderDto>.Ok(await service.CreateAsync(request, GetOperator()), "创建成功"));

    [HttpPost("{id:long}/submit")]
    public async Task<ActionResult<ApiResult<OutboundOrderDto>>> Submit(long id) =>
        Ok(ApiResult<OutboundOrderDto>.Ok(await service.SubmitAsync(id, GetOperator()), "提交成功"));

    [HttpPost("{id:long}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<OutboundOrderDto>>> Approve(long id) =>
        Ok(ApiResult<OutboundOrderDto>.Ok(await service.ApproveAsync(id, GetOperator()), "审核通过"));

    [HttpPost("{id:long}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<OutboundOrderDto>>> Reject(long id, [FromBody] RejectOrderRequest? request) =>
        Ok(ApiResult<OutboundOrderDto>.Ok(await service.RejectAsync(id, GetOperator(), request?.Reason), "已驳回"));

    [HttpPost("{id:long}/cancel")]
    public async Task<ActionResult<ApiResult<OutboundOrderDto>>> Cancel(long id) =>
        Ok(ApiResult<OutboundOrderDto>.Ok(await service.CancelAsync(id, GetOperator()), "已取消"));
}

[ApiController]
[Route("api/stock-transfers")]
[Authorize]
public class StockTransfersController(IStockTransferService service) : OrderControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResult<PagedResult<StockTransferDto>>>> GetPaged(
        [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] OrderStatus? status = null) =>
        Ok(ApiResult<PagedResult<StockTransferDto>>.Ok(await service.GetPagedAsync(pageIndex, pageSize, status)));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ApiResult<StockTransferDto>>> GetById(long id)
    {
        var data = await service.GetByIdAsync(id);
        return data is null ? NotFound(ApiResult<StockTransferDto>.Fail("调拨单不存在", 404)) : Ok(ApiResult<StockTransferDto>.Ok(data));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResult<StockTransferDto>>> Create([FromBody] CreateTransferRequest request) =>
        Ok(ApiResult<StockTransferDto>.Ok(await service.CreateAsync(request, GetOperator()), "创建成功"));

    [HttpPost("{id:long}/submit")]
    public async Task<ActionResult<ApiResult<StockTransferDto>>> Submit(long id) =>
        Ok(ApiResult<StockTransferDto>.Ok(await service.SubmitAsync(id, GetOperator()), "提交成功"));

    [HttpPost("{id:long}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<StockTransferDto>>> Approve(long id) =>
        Ok(ApiResult<StockTransferDto>.Ok(await service.ApproveAsync(id, GetOperator()), "审核通过"));

    [HttpPost("{id:long}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<StockTransferDto>>> Reject(long id, [FromBody] RejectOrderRequest? request) =>
        Ok(ApiResult<StockTransferDto>.Ok(await service.RejectAsync(id, GetOperator(), request?.Reason), "已驳回"));

    [HttpPost("{id:long}/cancel")]
    public async Task<ActionResult<ApiResult<StockTransferDto>>> Cancel(long id) =>
        Ok(ApiResult<StockTransferDto>.Ok(await service.CancelAsync(id, GetOperator()), "已取消"));
}

[ApiController]
[Route("api/stock-checks")]
[Authorize]
public class StockChecksController(IStockCheckService service) : OrderControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResult<PagedResult<StockCheckDto>>>> GetPaged(
        [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10, [FromQuery] OrderStatus? status = null) =>
        Ok(ApiResult<PagedResult<StockCheckDto>>.Ok(await service.GetPagedAsync(pageIndex, pageSize, status)));

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ApiResult<StockCheckDto>>> GetById(long id)
    {
        var data = await service.GetByIdAsync(id);
        return data is null ? NotFound(ApiResult<StockCheckDto>.Fail("盘点单不存在", 404)) : Ok(ApiResult<StockCheckDto>.Ok(data));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResult<StockCheckDto>>> Create([FromBody] CreateStockCheckRequest request) =>
        Ok(ApiResult<StockCheckDto>.Ok(await service.CreateAsync(request, GetOperator()), "创建成功"));

    [HttpPost("{id:long}/submit")]
    public async Task<ActionResult<ApiResult<StockCheckDto>>> Submit(long id) =>
        Ok(ApiResult<StockCheckDto>.Ok(await service.SubmitAsync(id, GetOperator()), "提交成功"));

    [HttpPost("{id:long}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<StockCheckDto>>> Approve(long id) =>
        Ok(ApiResult<StockCheckDto>.Ok(await service.ApproveAsync(id, GetOperator()), "审核通过"));

    [HttpPost("{id:long}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResult<StockCheckDto>>> Reject(long id, [FromBody] RejectOrderRequest? request) =>
        Ok(ApiResult<StockCheckDto>.Ok(await service.RejectAsync(id, GetOperator(), request?.Reason), "已驳回"));

    [HttpPost("{id:long}/cancel")]
    public async Task<ActionResult<ApiResult<StockCheckDto>>> Cancel(long id) =>
        Ok(ApiResult<StockCheckDto>.Ok(await service.CancelAsync(id, GetOperator()), "已取消"));
}

public abstract class OrderControllerBase : ControllerBase
{
    protected string GetOperator() => User.FindFirstValue(ClaimTypes.Name) ?? "system";
}
