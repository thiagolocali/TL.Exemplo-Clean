namespace TL.Application.Common.Models;

public class ApiResponse<T>
{
    public bool Success { get; private set; }
    public T? Data { get; private set; }
    public string? Message { get; private set; }
    public IReadOnlyList<string> Errors { get; private set; } = [];

    private ApiResponse() { }

    public static ApiResponse<T> Ok(T data, string? message = null) =>
        new() { Success = true, Data = data, Message = message };

    public static ApiResponse<T> Fail(IEnumerable<string> errors, string? message = null) =>
        new() { Success = false, Message = message, Errors = errors.ToList().AsReadOnly() };

    public static ApiResponse<T> Fail(string error, string? message = null) =>
        Fail([error], message);
}

public class ApiResponse
{
    public bool Success { get; private set; }
    public string? Message { get; private set; }
    public IReadOnlyList<string> Errors { get; private set; } = [];

    private ApiResponse() { }

    public static ApiResponse Ok(string? message = null) =>
        new() { Success = true, Message = message };

    public static ApiResponse Fail(IEnumerable<string> errors, string? message = null) =>
        new() { Success = false, Message = message, Errors = errors.ToList().AsReadOnly() };

    public static ApiResponse Fail(string error, string? message = null) =>
        Fail([error], message);
}
