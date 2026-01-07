using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSettingEventById : RequestHandler<TryGetSettingEventById.Request, SettingEvent>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSettingEventById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override SettingEvent Handle(Request request)
        {
            if (request.SettingEventId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<SettingEvent>(request.SettingEventId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SettingEvent>
        {
            public Request(int settingEventId)
            {
                SettingEventId = settingEventId;
            }

            public int SettingEventId { get; }
        }
    }
}