using MediatR;

namespace BabyMonitor.API.Common.Behaviors;


public interface IWriteRequest { }


public sealed class WriteGate
{
    public SemaphoreSlim Semaphore { get; } = new(1, 1);
}

public class WriteBehavior<TRequest, TResponse>(WriteGate gate)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request,
        RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (request is not IWriteRequest)
            return await next();

        await gate.Semaphore.WaitAsync(ct);
        try { return await next(); }
        finally { gate.Semaphore.Release(); }
    }
}
