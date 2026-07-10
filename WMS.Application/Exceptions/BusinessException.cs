namespace WMS.Application.Exceptions;

public class BusinessException : Exception
{
    public int Code { get; }

    public BusinessException(string message, int code = 400) : base(message)
    {
        Code = code;
    }
}

public class NotFoundException : BusinessException
{
    public NotFoundException(string message) : base(message, 404) { }
}

public class UnauthorizedBusinessException : BusinessException
{
    public UnauthorizedBusinessException(string message) : base(message, 401) { }
}

public class ForbiddenBusinessException : BusinessException
{
    public ForbiddenBusinessException(string message) : base(message, 403) { }
}
