using WMS.Application.Exceptions;
using WMS.Domain.Enums;

namespace WMS.Application.Common;

public static class OrderNoGenerator
{
    public static string Next(string prefix) =>
        $"{prefix}{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(100, 999)}";
}

public static class OrderStatusHelper
{
    public static string GetName(OrderStatus status) => status switch
    {
        OrderStatus.Draft => "草稿",
        OrderStatus.Submitted => "已提交",
        OrderStatus.Approved => "已审核",
        OrderStatus.Rejected => "已驳回",
        OrderStatus.Processing => "处理中",
        OrderStatus.Completed => "已完成",
        OrderStatus.Cancelled => "已取消",
        _ => status.ToString()
    };

    public static void EnsureStatus(OrderStatus current, params OrderStatus[] allowed)
    {
        if (!allowed.Contains(current))
            throw new BusinessException($"当前状态 [{GetName(current)}] 不允许执行此操作");
    }
}
