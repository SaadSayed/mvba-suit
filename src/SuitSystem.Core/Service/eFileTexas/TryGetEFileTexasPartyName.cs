using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class TryGetEFileTexasPartyName : RequestHandler<TryGetEFileTexasPartyName.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetEFileTexasPartyName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        private string Get(string courtCode, string caseTypeCode, string partyCode)
        {
            var notification = _mediator.GetPartyTypes(courtCode, caseTypeCode);
            return notification.Item2.IsValid
                ? notification.Item1.FirstOrDefault(x => x.Code == partyCode)?.Name
                : null;
        }

        protected override string Handle(Request request)
        {
            return Get(request.CourtCode, request.CaseTypeCode, request.PartyCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string courtCode, string caseTypeCode, string partyCode)
            {
                CourtCode = courtCode;
                CaseTypeCode = caseTypeCode;
                PartyCode = partyCode;
            }

            public string CourtCode { get; }
            public string CaseTypeCode { get; }
            public string PartyCode { get; }
        }
    }
}