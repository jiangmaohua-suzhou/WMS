using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Application.Common;
using WMS.Application.DTOs.Product;
using WMS.Application.Interfaces;

namespace WMS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResult<PagedResult<ProductDto>>>> GetPaged(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? keyword = null)
    {
        var data = await productService.GetPagedAsync(pageIndex, pageSize, keyword);
        return Ok(ApiResult<PagedResult<ProductDto>>.Ok(data));
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ApiResult<ProductDto>>> GetById(long id)
    {
        var data = await productService.GetByIdAsync(id);
        return data is null
            ? NotFound(ApiResult<ProductDto>.Fail("产品不存在", 404))
            : Ok(ApiResult<ProductDto>.Ok(data));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResult<ProductDto>>> Create([FromBody] CreateProductRequest request) =>
        Ok(ApiResult<ProductDto>.Ok(await productService.CreateAsync(request), "创建成功"));

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ApiResult<ProductDto>>> Update(long id, [FromBody] UpdateProductRequest request)
    {
        var data = await productService.UpdateAsync(id, request);
        return data is null
            ? NotFound(ApiResult<ProductDto>.Fail("产品不存在", 404))
            : Ok(ApiResult<ProductDto>.Ok(data, "更新成功"));
    }

    [HttpDelete("{id:long}")]
    public async Task<ActionResult<ApiResult>> Delete(long id)
    {
        var success = await productService.DeleteAsync(id);
        return success
            ? Ok(ApiResult.Ok("删除成功"))
            : NotFound(ApiResult.Fail("产品不存在", 404));
    }
}
