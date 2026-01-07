using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetPaymentAccountForCourt : RequestHandler<GetPaymentAccountForCourt.Request, EFileTexasPaymentAccount>
    {

        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPaymentAccountForCourt(
            IRavenDbRepository repository)
        {
            _ravenDbRepository = repository;
        }

        [CanBeNull]
        protected override EFileTexasPaymentAccount Handle(Request request)
        {
            if (request.CourtCode is null)
            {
                return null;
            }
            return _ravenDbRepository.Get<EFileTexasPaymentAccount>(request.CourtCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EFileTexasPaymentAccount>
        {
            public string CourtCode { get; }

            public Request(string courtCode)
            {
                CourtCode = courtCode;
            }
        }
    }
}