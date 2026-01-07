using System.Linq;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class TryGetEFileTexasRemedyName : RequestHandler<TryGetEFileTexasRemedyName.Request, string>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetEFileTexasRemedyName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        private string Get(string courtCode, string caseCategoryCode, string remedyCode)
        {
            var notification = _mediator.Send(new GetEFileTexasRemedyCodes.Request(courtCode, caseCategoryCode)).Result;
            return notification.Item2.IsValid ? notification.Item1.FirstOrDefault(x => x.Code == remedyCode)?.Name : null;
        }

        protected override string Handle(Request request)
        {
            return Get(request.CourtCode, request.CaseCategoryCode, request.RemedyCode);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<string>
        {
            public Request(string courtCode, string caseCategoryCode, string remedyCode)
            {
                CourtCode = courtCode;
                CaseCategoryCode = caseCategoryCode;
                RemedyCode = remedyCode;
            }

            public string CourtCode { get; }
            public string CaseCategoryCode { get; }
            public string RemedyCode { get; }
        }
    }
}