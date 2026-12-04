using MediatR;

namespace Pinterest.Application.Abstractions.Messaging
{
    /// <summary>Use case that reads state without changing it.</summary>
    public interface IQuery<out TResult> : IRequest<TResult>;
}
