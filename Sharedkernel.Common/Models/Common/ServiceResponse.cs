using System.Text.Json;

namespace Sharedkernel.Common.Models.Common;

public class ServiceResponse
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;

    public static ServiceResponse Success(string message = "")
        => new()
        {
            IsSuccess = true,
            Message = message
        };

    public static ServiceResponse Failure(string message)
        => new()
        {
            IsSuccess = false,
            Message = message,
        };

    public override string ToString()
        => JsonSerializer.Serialize(this);
}

public class ServiceResponse<T> : ServiceResponse
{
    public T? Result { get; init; }

    public static ServiceResponse<T> Success(T result, string message = "")
        => new()
        {
            IsSuccess = true,
            Result = result,
            Message = message
        };

    public static new ServiceResponse<T> Failure(string message)
        => new()
        {
            IsSuccess = false,
            Message = message,
        };

    public override string ToString()
        => JsonSerializer.Serialize(this);
}