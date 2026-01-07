using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSettingById : RequestHandler<TryGetSettingById.Request, Setting>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSettingById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override Setting Handle(Request request)
        {
            if (request.SettingId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<Setting>(request.SettingId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Setting>
        {
            public Request(int settingId)
            {
                SettingId = settingId;
            }

            public int SettingId { get; }
        }
    }
}