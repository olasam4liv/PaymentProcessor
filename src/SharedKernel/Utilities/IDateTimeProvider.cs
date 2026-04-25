namespace SharedKernel.Utilities;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
