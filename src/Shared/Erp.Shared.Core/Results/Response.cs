using System;

namespace Erp.Shared.Core.Results;

public sealed class Response<T>
{
    public bool IsSuccess { get; private init; }
    public string Message { get; private init; } = string.Empty;
    public T? Data { get; private init; } 
    public int StatusCode { get; private init; }

    public static Response<T> Ok(T data, string message = "", int statusCode = 200)
    {
        return new Response<T>
        {
            IsSuccess = true,
            Message = message,
            Data = data,
            StatusCode = statusCode
        };
    }
}
