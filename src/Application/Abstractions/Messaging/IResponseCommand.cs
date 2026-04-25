using SharedKernel;

namespace Application.Abstractions.Messaging;

public interface IResponseCommand<TResponse>;

public interface IResponseCommandHandler<in TCommand, TResponse>
    where TCommand : IResponseCommand<TResponse>
{
    Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken);
}
