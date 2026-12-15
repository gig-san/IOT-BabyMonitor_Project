using FluentValidation;
using MediatR;

namespace BabyMonitor.API.Common.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    {
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            var context = new ValidationContext<TRequest>(request);

            foreach (var validator in validators)
            {
                var result = await validator.ValidateAsync(
                    context, cancellationToken);

                if (!result.IsValid)
                    throw new ValidationException(result.Errors);
            }

            return await next();
        }
    }
}
