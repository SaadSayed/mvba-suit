using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class TryGetEFileTexasFilingCodeName : RequestHandler<TryGetEFileTexasFilingCodeName.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetEFileTexasFilingCodeName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        private string Get(string courtCode, string caseCategoryCode, string caseTypeCode, string filingCode)
        {
            var notification = _mediator.GetFilingCodes(courtCode, caseCategoryCode, caseTypeCode, null);
            return notification.Item2.IsValid ? notification.Item1.FirstOrDefault(x => x.Code == filingCode)?.Name : null;
        }

        protected override string Handle(Request request)
        {
            return Get(request.CourtCode, request.CaseCategoryCode, request.CaseTypeCode, request.FilingCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string courtCode, string caseCategoryCode, string caseTypeCode, string filingCode)
            {
                CourtCode = courtCode;
                CaseCategoryCode = caseCategoryCode;
                CaseTypeCode = caseTypeCode;
                FilingCode = filingCode;
            }

            public string CourtCode { get; }
            public string CaseCategoryCode { get; }
            public string CaseTypeCode { get; }
            public string FilingCode { get; }
        }
    }
}