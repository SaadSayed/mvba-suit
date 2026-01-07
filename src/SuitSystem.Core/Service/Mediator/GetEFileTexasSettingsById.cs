using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetEFileTexasSettingsById : RequestHandler<GetEFileTexasSettingsById.Request, EFileTexasSettings>
    {
        private readonly ICachingRepository _cachingRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasSettingsById(
            ICachingRepository cachingRepository)
        {
            _cachingRepository = cachingRepository;
        }

        protected override EFileTexasSettings Handle(Request request)
        {
            return _cachingRepository
                .GetById<EFileTexasSettings>(request.EFileTexasSettingsId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasSettings>
        {
            public Request(int eFileTexasSettingsId)
            {
                EFileTexasSettingsId = eFileTexasSettingsId;
            }

            public int EFileTexasSettingsId { get; }
        }
    }
}