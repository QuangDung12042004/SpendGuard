// =============================================================================
// File: ValidationBehavior.cs
// Mục đích: Pipeline Behavior cho Mediator tự động chạy toàn bộ FluentValidation validator trước khi gọi Handler.
// Tác dụng: Thống nhất 1 tầng kiểm tra đầu vào duy nhất tại UseCases cho mọi kênh (HTTP Endpoint, Telegram Bot, Webhook).
// =============================================================================

using FluentValidation;
using Mediator;

namespace SpendGuard.UseCases.Behaviors;

public sealed class ValidationBehavior<TMessage, TResponse>(
    IEnumerable<IValidator<TMessage>> validators)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next(message, cancellationToken);
        }

        var context = new ValidationContext<TMessage>(message);
        var results = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = results
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count != 0)
        {
            throw new ValidationException(failures);
        }

        return await next(message, cancellationToken);
    }
}
