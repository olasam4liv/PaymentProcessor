namespace SharedKernel;

public class Result
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = default!;
    public string ResponseCode { get; set; } = default!;

    public static Result Success(string message = "")
    {
        return new Result()
        {
            IsSuccess = true,
            Message = message,
            ResponseCode = ResponseStatusCode.Successful.ResponseCode
        };
    }

    public static Result<T> Success<T>(T data, string message = "")
    {
        return new Result<T>()
        {
            IsSuccess = true,
            Message = message,
            Data = data,
            ResponseCode = ResponseStatusCode.Successful.ResponseCode
        };
    }

    public static Result Failure(string message = "", string responseCode = "")
    {
        return new Result()
        {
            IsSuccess = false,
            Message = message,
            ResponseCode = string.IsNullOrEmpty(responseCode) ? ResponseStatusCode.Failed.ResponseCode : responseCode
        };
    }

    public static Result<T> Failure<T>(T data, string message = "", string responseCode = "")
    {
        return new Result<T>()
        {
            IsSuccess = false,
            Data = data,
            Message = message,
            ResponseCode = string.IsNullOrEmpty(responseCode) ? ResponseStatusCode.Failed.ResponseCode : responseCode
        };
    }

    public static Result<T> Failure<T>(string message, string responseCode = "")
    {
        return new Result<T>()
        {
            IsSuccess = false,
            Data = default,
            Message = message,
            ResponseCode = string.IsNullOrEmpty(responseCode) ? ResponseStatusCode.Failed.ResponseCode : responseCode
        };
    }

    public static Result ValidationError(string message = "")
    {
        return new Result()
        {
            IsSuccess = false,
            Message = message ?? "One or more validation error occurred",
            ResponseCode = ResponseStatusCode.ValidationError.ResponseCode
        };
    }
}

public class Result<T> : Result
{
    public T? Data { get; set; }
}