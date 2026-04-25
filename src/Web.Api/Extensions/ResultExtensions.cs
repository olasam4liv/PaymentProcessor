using SharedKernel;

namespace Web.Api.Extensions;

public static class ResultExtensions
{
    public static TOut Match<TOut>(
        this Result result,
        Func<TOut> onSuccess,
        Func<Result, TOut> onFailure)
    {
        return result.IsSuccess ? onSuccess() : onFailure(result);
    }

    public static TOut Match<T, TOut>(
        this Result<T> result,
        Func<T, TOut> onSuccess,
        Func<Result<T>, TOut> onFailure)
    {
        if (result.IsSuccess && !EqualityComparer<T>.Default.Equals(result.Data, default!))
        {
            return onSuccess(result.Data!);
        }
        return onFailure(result);
    }
}
