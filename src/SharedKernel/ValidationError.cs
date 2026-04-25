using SharedKernel;
namespace SharedKernel;

public sealed record ValidationError : AppError
{
    public ValidationError(IReadOnlyList<AppError> errors)
        : base(
            "Validation.General",
            "One or more validation errors occurred",
            ErrorType.Validation)
    {
        Errors = errors;
    }

    public IReadOnlyList<AppError> Errors { get; }

    public static ValidationError FromResults(IEnumerable<Result> results) =>
        new(results.Where(r => !r.IsSuccess).Select(r => new AppError("Validation.Failure", r.Message, ErrorType.Validation)).ToList().AsReadOnly());
}
