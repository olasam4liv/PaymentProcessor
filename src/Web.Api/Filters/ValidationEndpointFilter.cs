using FluentValidation;

namespace Web.Api.Filters;

public sealed class ValidationEndpointFilter<T>(IValidator<T>? validator) : IEndpointFilter
    where T : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        if (validator is null)
        {
            return await next(context);
        }

        int argumentIndex = FindArgumentIndex(context);
        if (argumentIndex < 0 || context.Arguments[argumentIndex] is not T request)
        {
            return await next(context);
        }

        FluentValidation.Results.ValidationResult validationResult = await validator.ValidateAsync(request, context.HttpContext.RequestAborted);
        if (!validationResult.IsValid)
        {
            string firstError = validationResult.Errors.FirstOrDefault()?.ErrorMessage ?? "Validation failed.";
            return Results.BadRequest(AppError.Failure("BadRequest", firstError));
        }

        return await next(context);
    }

    private static int FindArgumentIndex(EndpointFilterInvocationContext context)
    {
        for (int i = 0; i < context.Arguments.Count; i++)
        {
            if (context.Arguments[i] is T)
            {
                return i;
            }
        }

        return -1;
    }
}