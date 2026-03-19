using ErrorOr;
using FluentValidation;
using MediatR;

namespace AquaMonitor.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IErrorOr
{
    private readonly IValidator<TRequest>? _validator;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validator = validators.FirstOrDefault();
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (_validator is null)
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await _validator.ValidateAsync(context, cancellationToken);

        if (validationResults.IsValid)
        {
            return await next();
        }

        var errors = validationResults.Errors.ConvertAll
        (validationFailure => Error.Validation
            (
                validationFailure.PropertyName,
                validationFailure.ErrorMessage)
        );

        return (dynamic)errors;
    }
}