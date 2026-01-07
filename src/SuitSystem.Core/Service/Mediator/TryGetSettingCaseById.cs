using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class TryGetSettingCaseById : RequestHandler<TryGetSettingCaseById.Request, SettingCase>
    {
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetSettingCaseById(
            IRepository repository)
        {
            _repository = repository;
        }

        [CanBeNull]
        protected override SettingCase Handle(Request request)
        {
            if (request.SettingCaseId <= 0)
            {
                return null;
            }

            return _repository
                .TryGet<SettingCase>(request.SettingCaseId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SettingCase>
        {
            public Request(int settingCaseId)
            {
                SettingCaseId = settingCaseId;
            }

            public int SettingCaseId { get; }
        }
    }
}