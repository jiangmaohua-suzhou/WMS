using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Application.Common;
using WMS.Application.DTOs.Warehouse;
using WMS.Application.Interfaces;

namespace WMS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WarehousesController(IWarehouseService warehouseService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResult<List<WarehouseDto>>>> GetAll()
    {
        var data = await warehouseService.GetAllAsync();
        return Ok(ApiResult<List<WarehouseDto>>.Ok(data));
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ApiResult<WarehouseDto>>> GetById(long id)
    {
        var data = await warehouseService.GetByIdAsync(id);
        return data is null
            ? NotFound(ApiResult<WarehouseDto>.Fail("仓库不存在", 404))
            : Ok(ApiResult<WarehouseDto>.Ok(data));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResult<WarehouseDto>>> Create([FromBody] CreateWarehouseRequest request) =>
        Ok(ApiResult<WarehouseDto>.Ok(await warehouseService.CreateAsync(request), "创建成功"));

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ApiResult<WarehouseDto>>> Update(long id, [FromBody] UpdateWarehouseRequest request)
    {
        var data = await warehouseService.UpdateAsync(id, request);
        return data is null
            ? NotFound(ApiResult<WarehouseDto>.Fail("仓库不存在", 404))
            : Ok(ApiResult<WarehouseDto>.Ok(data, "更新成功"));
    }

    [HttpDelete("{id:long}")]
    public async Task<ActionResult<ApiResult>> Delete(long id)
    {
        var success = await warehouseService.DeleteAsync(id);
        return success
            ? Ok(ApiResult.Ok("删除成功"))
            : NotFound(ApiResult.Fail("仓库不存在", 404));
    }
}
