using MediatR;

namespace Pinterest.Application.Abstractions.Messaging
{
    /// <summary>Use case that changes state and returns <typeparamref name="TResult"/>.</summary>
    public interface ICommand<out TResult> : IRequest<TResult>;

    /// <summary>Use case that changes state and returns nothing.</summary>
    public interface ICommand : IRequest;
}
