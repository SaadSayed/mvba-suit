using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Service.LastActions;

namespace SuitSystem.Core.Service.Mediator
{
    public interface IHaveMessagePriority : IRequest<Notification<ResultType>>
    {
        MessagePriority Priority { get; }
    }
}