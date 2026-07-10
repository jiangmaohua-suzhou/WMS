namespace WMS.Application.Common;

public class ApiResult<T>
{
    public int Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static ApiResult<T> Ok(T data, string message = "success") =>
        new() { Code = 200, Message = message, Data = data };

    public static ApiResult<T> Fail(string message, int code = 400) =>
        new() { Code = code, Message = message };
}

public class ApiResult : ApiResult<object>
{
    public static ApiResult Ok(string message = "success") =>
        new() { Code = 200, Message = message };

    public static new ApiResult Fail(string message, int code = 400) =>
        new() { Code = code, Message = message };
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = [];
    public int Total { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}
