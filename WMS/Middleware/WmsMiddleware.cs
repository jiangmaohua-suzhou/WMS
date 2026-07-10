using System.Diagnostics;
using System.Text.Json;
using WMS.Application.Common;
using WMS.Application.Exceptions;

namespace WMS.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (BusinessException ex)
        {
            logger.LogWarning(ex, "业务异常: {Message}", ex.Message);
            await WriteErrorAsync(context, ex.Code, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "未处理异常: {Message}", ex.Message);
            await WriteErrorAsync(context, 500, "服务器内部错误，请稍后重试");
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, int code, string message)
    {
        if (context.Response.HasStarted) return;
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = code >= 500 ? StatusCodes.Status500InternalServerError :
            code == 401 ? StatusCodes.Status401Unauthorized :
            code == 403 ? StatusCodes.Status403Forbidden :
            code == 404 ? StatusCodes.Status404NotFound :
            StatusCodes.Status400BadRequest;

        var result = ApiResult.Fail(message, code);
        await context.Response.WriteAsync(JsonSerializer.Serialize(result));
    }
}

public class CorrelationIdMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context, WMS.Application.Interfaces.ICorrelationContext correlationContext)
    {
        var correlationId = context.Request.Headers[HeaderName].FirstOrDefault()
            ?? context.TraceIdentifier
            ?? Guid.NewGuid().ToString("N");

        correlationContext.SetCorrelationId(correlationId);
        context.Response.Headers[HeaderName] = correlationId;
        using (loggerScope(context, correlationId))
        {
            await next(context);
        }
    }

    private static IDisposable? loggerScope(HttpContext context, string correlationId)
    {
        return context.RequestServices
            .GetService<ILoggerFactory>()?
            .CreateLogger("Correlation")
            .BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId });
    }
}

public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            await next(context);
            return;
        }

        var sw = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path;

        logger.LogInformation("请求开始 {Method} {Path}", method, path);
        await next(context);
        sw.Stop();
        logger.LogInformation("请求完成 {Method} {Path} 状态码={StatusCode} 耗时={Elapsed}ms",
            method, path, context.Response.StatusCode, sw.ElapsedMilliseconds);
    }
}
